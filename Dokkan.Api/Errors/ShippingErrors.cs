using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record ShippingErrors
{
    public static readonly Error NotFound =
        new("Shipping.NotFound", "Shipping rule not found", StatusCodes.Status404NotFound);

    public static readonly Error NoRuleApplicable =
        new("Shipping.NoRuleApplicable", "No shipping rule applies to this order", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedName =
        new("Shipping.DuplicatedName", "Another shipping rule with the same name already exists", StatusCodes.Status409Conflict);
}
