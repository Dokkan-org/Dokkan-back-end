using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record OrderErrors
{
    public static readonly Error NotFound =
        new("Order.NotFound", "Order not found", StatusCodes.Status404NotFound);

    public static readonly Error EmptyCart =
        new("Order.EmptyCart", "Cannot create order from empty cart", StatusCodes.Status400BadRequest);

    public static readonly Error InsufficientStock =
        new("Order.InsufficientStock", "Insufficient stock for one or more items", StatusCodes.Status400BadRequest);

    public static readonly Error InvalidStatus =
        new("Order.InvalidStatus", "Invalid order status transition", StatusCodes.Status400BadRequest);

    public static readonly Error CannotCancel =
        new("Order.CannotCancel", "Order cannot be cancelled in current status", StatusCodes.Status400BadRequest);

    public static readonly Error PaymentFailed =
        new("Order.PaymentFailed", "Payment processing failed", StatusCodes.Status402PaymentRequired);

    public static readonly Error Unauthorized =
        new("Order.Unauthorized", "You are not authorized to view this order", StatusCodes.Status403Forbidden);

    public static readonly Error InvalidCoupon =
        new("Order.InvalidCoupon", "Invalid or expired coupon", StatusCodes.Status400BadRequest);

    public static readonly Error NoShippingRule =
        new("Order.NoShippingRule", "No applicable shipping rule found", StatusCodes.Status400BadRequest);
}
