using Dokkan.Api.Abstractions.Consts;
using FluentValidation;

namespace Dokkan.Api.Contracts.Variants;

public class VariantRequestValidator:AbstractValidator<VariantRequest>
{

    public VariantRequestValidator()
    {
        RuleFor(x=>x.SKU)
            .NotEmpty().WithMessage("SKU is required")
            .MaximumLength(50).WithMessage("SKU must not exceed 50 characters")
            .Matches(RegexPatterns.SKU).WithMessage("SKU must contain only uppercase English letters, numbers, '-' and '_'");

        RuleFor(x => x.Color)
            .MaximumLength(20).WithMessage("Color must not exceed 20 characters");

        RuleFor(x => x.Size)
            .MaximumLength(15).WithMessage("Size must not exceed 15 characters");

        RuleFor(x => x.OverridePrice)
         .GreaterThanOrEqualTo(0)
         .WithMessage("Price must be greater than or equal zero");


    }
}
