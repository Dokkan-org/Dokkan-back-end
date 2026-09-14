using Dokkan.Api.Entities;

namespace Dokkan.Api.Contracts.Coupons;

public record CouponRequest(
    string Code,
    string? Description,
    CouponDiscountType DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    int? UsageLimit,
    int? PerUserLimit,
    DateTime ValidFrom,
    DateTime ValidTo);
