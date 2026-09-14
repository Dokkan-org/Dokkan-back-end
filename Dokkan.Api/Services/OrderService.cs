using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Orders;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Hangfire;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Dokkan.Api.Services;

public class OrderService(ApplicationDbContext context, ICouponService couponService) : IOrderService
{
    private readonly ApplicationDbContext _context = context;
    private readonly ICouponService _couponService = couponService;

    public async Task<Result<OrderResponse>> CreateFromCartAsync(string userId, CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Variant)
                    .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null || cart.CartItems.Count == 0)
            return Result.Failure<OrderResponse>(OrderErrors.EmptyCart);

        decimal subTotal = 0;
        var orderItems = new List<OrderItem>();

        foreach (var cartItem in cart.CartItems)
        {
            var unitPrice = cartItem.Variant.OverridePrice ?? cartItem.Variant.Product.BasePrice;
            var itemTotal = unitPrice * cartItem.Quantity;

            orderItems.Add(new OrderItem
            {
                VariantId = cartItem.VariantId,
                Quantity = cartItem.Quantity,
                UnitPrice = unitPrice,
                TotalPrice = itemTotal
            });

            subTotal += itemTotal;
        }

        decimal discount = 0;
        if (!string.IsNullOrEmpty(request.CouponCode))
        {
            var applyResult = await _couponService.ApplyAsync(userId, request.CouponCode, 0, subTotal, cancellationToken);
            if (applyResult.IsSuccess)
            {
                var validateResult = await _couponService.ValidateAsync(userId, request.CouponCode, subTotal, cancellationToken);
                if (validateResult.IsSuccess && validateResult.Value.IsValid)
                    discount = validateResult.Value.DiscountAmount;
            }
        }

        var taxConfig = await _context.TaxConfigs.FirstOrDefaultAsync(t => t.IsActive, cancellationToken);
        var taxRate = taxConfig?.Rate ?? 0;
        var taxableAmount = subTotal - discount;
        var taxAmount = Math.Max(0, taxableAmount * taxRate);

        var shippingCost = await CalculateShippingAsync(subTotal, cancellationToken);

        var total = Math.Max(0, taxableAmount + taxAmount + shippingCost);

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Pending,
            SubTotal = subTotal,
            Discount = discount,
            TaxAmount = taxAmount,
            ShippingCost = shippingCost,
            Total = total,
            CouponCode = request.CouponCode,
            ShippingAddress = request.ShippingAddress,
            Notes = request.Notes,
            OrderItems = orderItems
        };

        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        BackgroundJob.Schedule(() => ExpireOrderIfNotPaid(order.Id), TimeSpan.FromMinutes(15));

        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await BuildOrderResponseAsync(order.Id, cancellationToken);
        return response;
    }

    public async Task<Result<OrderResponse>> GetAsync(string userId, int id, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result.Failure<OrderResponse>(OrderErrors.NotFound);

        if (order.UserId != userId)
            return Result.Failure<OrderResponse>(OrderErrors.Unauthorized);

        return await BuildOrderResponseAsync(id, cancellationToken);
    }

    public async Task<Result<PaginatedList<OrderListResponse>>> GetUserOrdersAsync(string userId, OrderFilters filters, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = _context.Orders
            .Where(o => o.UserId == userId);

        query = ApplyFilters(query, filters);

        var source = query.ProjectToType<OrderListResponse>();

        var orders = await PaginatedList<OrderListResponse>.CreateAsync(source, filters.PageSize, filters.PageNumber, cancellationToken);
        return Result.Success(orders);
    }

    public async Task<Result<PaginatedList<OrderListResponse>>> GetAllAsync(OrderFilters filters, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = _context.Orders;

        query = ApplyFilters(query, filters);

        var source = query.ProjectToType<OrderListResponse>();

        var orders = await PaginatedList<OrderListResponse>.CreateAsync(source, filters.PageSize, filters.PageNumber, cancellationToken);
        return Result.Success(orders);
    }

    public async Task<Result> UpdateStatusAsync(int id, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order is null)
            return Result.Failure(OrderErrors.NotFound);

        if (!IsValidStatusTransition(order.Status, status))
            return Result.Failure(OrderErrors.InvalidStatus);

        order.Status = status;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> CancelAsync(string userId, int id, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId, cancellationToken);

        if (order is null)
            return Result.Failure(OrderErrors.NotFound);

        if (order.Status != OrderStatus.Pending)
            return Result.Failure(OrderErrors.CannotCancel);

        order.Status = OrderStatus.Cancelled;

        if (!string.IsNullOrEmpty(order.CouponCode))
        {
            var couponUsage = await _context.CouponUsages
                .FirstOrDefaultAsync(cu => cu.OrderId == id, cancellationToken);

            if (couponUsage is not null)
            {
                var coupon = await _context.Coupons.FindAsync(couponUsage.CouponId);
                if (coupon is not null)
                    coupon.UsedCount--;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task ExpireReservationsAsync()
    {
        var expiredReservations = await _context.StockReservations
            .Where(sr => sr.IsActive && sr.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync();

        foreach (var reservation in expiredReservations)
            reservation.IsActive = false;

        await _context.SaveChangesAsync();
    }

    public async Task ExpireOrderIfNotPaid(int orderId)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is not null && order.Status == OrderStatus.Pending)
        {
            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
        }
    }

    private async Task<Result<OrderResponse>> BuildOrderResponseAsync(int orderId, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Variant)
                    .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order is null)
            return Result.Failure<OrderResponse>(OrderErrors.NotFound);

        var items = order.OrderItems.Adapt<List<OrderItemResponse>>();

        var response = new OrderResponse(
            order.Id,
            order.Status.ToString(),
            order.SubTotal,
            order.Discount,
            order.TaxAmount,
            order.ShippingCost,
            order.Total,
            order.CouponCode,
            order.ShippingAddress,
            order.Notes,
            order.CreatedOn,
            items);

        return Result.Success(response);
    }

    private async Task<decimal> CalculateShippingAsync(decimal subTotal, CancellationToken cancellationToken)
    {
        var rules = await _context.ShippingRules
            .Where(r => r.IsActive)
            .OrderBy(r => r.MinOrderAmount)
            .ToListAsync(cancellationToken);

        foreach (var rule in rules)
        {
            if (rule.MinOrderAmount.HasValue && subTotal < rule.MinOrderAmount.Value)
                continue;

            if (rule.MaxOrderAmount.HasValue && subTotal > rule.MaxOrderAmount.Value)
                continue;

            return rule.Type switch
            {
                ShippingType.FlatRate => rule.Value,
                ShippingType.Percentage => subTotal * rule.Value / 100,
                ShippingType.Free => 0,
                _ => rule.Value
            };
        }

        return 0;
    }

    private static IQueryable<Order> ApplyFilters(IQueryable<Order> query, OrderFilters filters)
    {
        if (!string.IsNullOrEmpty(filters.Status) && Enum.TryParse<OrderStatus>(filters.Status, true, out var status))
            query = query.Where(o => o.Status == status);

        if (filters.FromDate.HasValue)
            query = query.Where(o => o.CreatedOn >= filters.FromDate.Value);

        if (filters.ToDate.HasValue)
            query = query.Where(o => o.CreatedOn <= filters.ToDate.Value);

        if (!string.IsNullOrEmpty(filters.SearchValue))
            query = query.Where(o => o.Id.ToString().Contains(filters.SearchValue));

        if (!string.IsNullOrEmpty(filters.SortColumn))
            query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");

        return query;
    }

    private static bool IsValidStatusTransition(OrderStatus current, OrderStatus next)
    {
        return current switch
        {
            OrderStatus.Pending => next is OrderStatus.Confirmed or OrderStatus.Cancelled,
            OrderStatus.Confirmed => next is OrderStatus.Processing or OrderStatus.Cancelled,
            OrderStatus.Processing => next is OrderStatus.Shipped or OrderStatus.Cancelled,
            OrderStatus.Shipped => next is OrderStatus.Delivered,
            OrderStatus.Delivered => next is OrderStatus.Refunded,
            _ => false
        };
    }
}
