using Dokkan.Api.Contracts.Common;

namespace Dokkan.Api.Contracts.Shipping;

public record ShippingRuleFilters : RequestFilters
{
    public string? Type { get; init; }
}
