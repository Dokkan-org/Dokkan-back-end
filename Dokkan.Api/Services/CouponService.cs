using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Coupons;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Dokkan.Api.Services;

public class CouponService(ApplicationDbContext context) : ICouponService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<ValidateCouponResponse>> ValidateAsync(string userId, string code, decimal orderTotal, CancellationToken cancellationToken = default)
    {
        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(c => c.Code == code && c.IsActive, cancellationToken);

        if (coupon is null)
            return Result.Success(new ValidateCouponResponse(false, null, null, 0, "Invalid coupon code"));

        if (coupon.ValidFrom > DateTime.UtcNow)
            return Result.Success(new ValidateCouponResponse(false, null, null, 0, "Coupon is not yet valid"));

        if (coupon.ValidTo < DateTime.UtcNow)
            return Result.Success(new ValidateCouponResponse(false, null, null, 0, "Coupon has expired"));

        if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
            return Result.Success(new ValidateCouponResponse(false, null, null, 0, "Coupon usage limit reached"));

        if (coupon.PerUserLimit.HasValue)
        {
            var userUsageCount = await _context.CouponUsages
                .CountAsync(cu => cu.CouponId == coupon.Id && cu.UserId == userId, cancellationToken);

            if (userUsageCount >= coupon.PerUserLimit.Value)
                return Result.Success(new ValidateCouponResponse(false, null, null, 0, "You have reached the usage limit for this coupon"));
        }

        if (orderTotal < coupon.MinOrderAmount)
            return Result.Success(new ValidateCouponResponse(false, null, null, 0, $"Order does not meet the minimum amount of {coupon.MinOrderAmount:C}"));

        var discountAmount = CalculateDiscount(coupon.DiscountType, coupon.DiscountValue, orderTotal, coupon.MaxDiscountAmount);

        return Result.Success(new ValidateCouponResponse(
            true,
            coupon.Code,
            coupon.DiscountType.ToString(),
            discountAmount,
            "Coupon applied successfully"));
    }

    public async Task<Result> ApplyAsync(string userId, string code, int orderId, decimal orderTotal, CancellationToken cancellationToken = default)
    {
        var validateResult = await ValidateAsync(userId, code, orderTotal, cancellationToken);
        if (validateResult.IsFailure)
            return Result.Failure(validateResult.Error);

        if (!validateResult.Value.IsValid)
            return Result.Failure(CouponErrors.InvalidCode);

        var coupon = await _context.Coupons
            .FirstAsync(c => c.Code == code && c.IsActive, cancellationToken);

        coupon.UsedCount++;

        var couponUsage = new CouponUsage
        {
            CouponId = coupon.Id,
            UserId = userId,
            OrderId = orderId
        };

        await _context.CouponUsages.AddAsync(couponUsage, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<PaginatedList<CouponResponse>>> GetAllAsync(RequestFilters filters, CancellationToken cancellationToken = default)
    {
        IQueryable<Coupon> query = _context.Coupons.AsNoTracking();

        if (!string.IsNullOrEmpty(filters.SearchValue))
            query = query.Where(c => c.Code.Contains(filters.SearchValue));

        if (!string.IsNullOrEmpty(filters.SortColumn))
            query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");

        var source = query.ProjectToType<CouponResponse>();
        var coupons = await PaginatedList<CouponResponse>.CreateAsync(source, filters.PageSize, filters.PageNumber, cancellationToken);

        return Result.Success(coupons);
    }

    public async Task<Result<CouponResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        var coupon = await _context.Coupons
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectToType<CouponResponse>()
            .FirstOrDefaultAsync(cancellationToken);

        if (coupon is null)
            return Result.Failure<CouponResponse>(CouponErrors.NotFound);

        return Result.Success(coupon);
    }

    public async Task<Result<CouponResponse>> CreateAsync(CouponRequest request, CancellationToken cancellationToken = default)
    {
        var codeExists = await _context.Coupons
            .AnyAsync(c => c.Code == request.Code, cancellationToken);

        if (codeExists)
            return Result.Failure<CouponResponse>(CouponErrors.DuplicatedCode);

        var coupon = request.Adapt<Coupon>();
        coupon.IsActive = true;

        await _context.Coupons.AddAsync(coupon, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(coupon.Adapt<CouponResponse>());
    }

    public async Task<Result> UpdateAsync(int id, CouponRequest request, CancellationToken cancellationToken = default)
    {
        var coupon = await _context.Coupons.FindAsync(id);

        if (coupon is null)
            return Result.Failure(CouponErrors.NotFound);

        var codeExists = await _context.Coupons
            .AnyAsync(c => c.Code == request.Code && c.Id != id, cancellationToken);

        if (codeExists)
            return Result.Failure(CouponErrors.DuplicatedCode);

        request.Adapt(coupon);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var coupon = await _context.Coupons.FindAsync(id);

        if (coupon is null)
            return Result.Failure(CouponErrors.NotFound);

        coupon.IsActive = !coupon.IsActive;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static decimal CalculateDiscount(CouponDiscountType type, decimal discountValue, decimal orderTotal, decimal? maxDiscount)
    {
        decimal discount = type switch
        {
            CouponDiscountType.Percentage => orderTotal * discountValue / 100,
            CouponDiscountType.Fixed => discountValue,
            _ => 0
        };

        if (maxDiscount.HasValue && discount > maxDiscount.Value)
            discount = maxDiscount.Value;

        return discount;
    }
}
