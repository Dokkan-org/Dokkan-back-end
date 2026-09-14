namespace Dokkan.Api.Contracts.Orders;

public record CreateOrderRequest(
    string ShippingAddress,
    string? CouponCode,
    string? Notes);
