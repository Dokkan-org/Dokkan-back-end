using FluentValidation;

namespace Dokkan.Api.Contracts.Shipping;

public class ShippingRuleRequestValidator : AbstractValidator<ShippingRuleRequest>
{
    public ShippingRuleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid shipping type");

        RuleFor(x => x.Value)
            .GreaterThanOrEqualTo(0).WithMessage("Value must be non-negative");

        RuleFor(x => x.MinOrderAmount)
            .GreaterThanOrEqualTo(0).When(x => x.MinOrderAmount.HasValue)
            .WithMessage("Min order amount must be non-negative");

        RuleFor(x => x.MaxOrderAmount)
            .GreaterThanOrEqualTo(0).When(x => x.MaxOrderAmount.HasValue)
            .WithMessage("Max order amount must be non-negative");
    }
}
