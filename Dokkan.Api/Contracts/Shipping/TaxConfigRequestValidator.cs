using FluentValidation;

namespace Dokkan.Api.Contracts.Shipping;

public class TaxConfigRequestValidator : AbstractValidator<TaxConfigRequest>
{
    public TaxConfigRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Rate)
            .InclusiveBetween(0, 1).WithMessage("Tax rate must be between 0 and 1 (e.g., 0.15 for 15%)");
    }
}
