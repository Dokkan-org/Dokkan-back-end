namespace Dokkan.Api.Contracts.Coupons;

public record CouponResponse(
    int Id,
    string Code,
    string? Description,
    string DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    int? UsageLimit,
    int UsedCount,
    int? PerUserLimit,
    DateTime ValidFrom,
    DateTime ValidTo,
    bool IsActive);
