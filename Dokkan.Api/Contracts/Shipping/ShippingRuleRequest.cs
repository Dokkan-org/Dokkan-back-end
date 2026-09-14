using Dokkan.Api.Entities;

namespace Dokkan.Api.Contracts.Shipping;

public record ShippingRuleRequest(
    string Name,
    ShippingType Type,
    decimal Value,
    decimal? MinOrderAmount,
    decimal? MaxOrderAmount);
