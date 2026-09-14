using Dokkan.Api.Abstractions.Consts;
using FluentValidation;

namespace Dokkan.Api.Contracts.Users;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required")
            .MinimumLength(8).WithMessage("New password must be at least 8 characters")
            .Matches(RegexPatterns.Password)
            .WithMessage("Password must contain uppercase, lowercase, number and special character");
    }
}
