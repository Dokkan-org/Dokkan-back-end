using FluentValidation;

namespace Dokkan.Api.Contracts.Coupons;

public class CouponRequestValidator : AbstractValidator<CouponRequest>
{
    public CouponRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required")
            .MaximumLength(50).WithMessage("Code must not exceed 50 characters")
            .Matches("^[A-Z0-9_-]+$").WithMessage("Code must contain only uppercase letters, numbers, '-' and '_'");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

        RuleFor(x => x.DiscountValue)
            .GreaterThan(0).WithMessage("Discount value must be greater than zero");

        RuleFor(x => x.DiscountType)
            .IsInEnum().WithMessage("Invalid discount type");

        RuleFor(x => x.MinOrderAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum order amount must be non-negative");

        RuleFor(x => x.MaxDiscountAmount)
            .GreaterThanOrEqualTo(0).When(x => x.MaxDiscountAmount.HasValue)
            .WithMessage("Max discount amount must be non-negative");

        RuleFor(x => x.UsageLimit)
            .GreaterThan(0).When(x => x.UsageLimit.HasValue)
            .WithMessage("Usage limit must be greater than zero");

        RuleFor(x => x.PerUserLimit)
            .GreaterThan(0).When(x => x.PerUserLimit.HasValue)
            .WithMessage("Per user limit must be greater than zero");

        RuleFor(x => x.ValidTo)
            .GreaterThan(x => x.ValidFrom).WithMessage("Valid to must be after valid from");
    }
}
