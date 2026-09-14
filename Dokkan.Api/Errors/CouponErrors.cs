using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record CouponErrors
{
    public static readonly Error NotFound =
        new("Coupon.NotFound", "Coupon not found", StatusCodes.Status404NotFound);

    public static readonly Error InvalidCode =
        new("Coupon.InvalidCode", "Invalid coupon code", StatusCodes.Status400BadRequest);

    public static readonly Error Expired =
        new("Coupon.Expired", "Coupon has expired", StatusCodes.Status400BadRequest);

    public static readonly Error NotYetValid =
        new("Coupon.NotYetValid", "Coupon is not yet valid", StatusCodes.Status400BadRequest);

    public static readonly Error UsageLimitReached =
        new("Coupon.UsageLimitReached", "Coupon usage limit has been reached", StatusCodes.Status400BadRequest);

    public static readonly Error PerUserLimitReached =
        new("Coupon.PerUserLimitReached", "You have reached the usage limit for this coupon", StatusCodes.Status400BadRequest);

    public static readonly Error MinOrderNotMet =
        new("Coupon.MinOrderNotMet", "Order does not meet the minimum amount for this coupon", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedCode =
        new("Coupon.DuplicatedCode", "Another coupon with the same code already exists", StatusCodes.Status409Conflict);

    public static readonly Error Inactive =
        new("Coupon.Inactive", "Coupon is not active", StatusCodes.Status400BadRequest);
}
