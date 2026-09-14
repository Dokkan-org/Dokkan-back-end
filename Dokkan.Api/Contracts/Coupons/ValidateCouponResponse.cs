namespace Dokkan.Api.Contracts.Coupons;

public record ValidateCouponResponse(
    bool IsValid,
    string? Code,
    string? DiscountType,
    decimal DiscountAmount,
    string? Message);
