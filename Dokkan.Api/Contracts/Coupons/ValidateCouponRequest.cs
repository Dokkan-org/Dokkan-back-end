namespace Dokkan.Api.Contracts.Coupons;

public record ValidateCouponRequest(string Code, decimal OrderTotal);
