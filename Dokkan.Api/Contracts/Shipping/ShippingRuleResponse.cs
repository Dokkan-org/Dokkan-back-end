namespace Dokkan.Api.Contracts.Shipping;

public record ShippingRuleResponse(
    int Id,
    string Name,
    string Type,
    decimal Value,
    decimal? MinOrderAmount,
    decimal? MaxOrderAmount,
    bool IsActive);
