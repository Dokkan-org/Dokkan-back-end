namespace Dokkan.Api.Contracts.Orders;

public record OrderResponse(
    int Id,
    string Status,
    decimal SubTotal,
    decimal Discount,
    decimal TaxAmount,
    decimal ShippingCost,
    decimal Total,
    string? CouponCode,
    string ShippingAddress,
    string? Notes,
    DateTime CreatedOn,
    IReadOnlyList<OrderItemResponse> Items);
