using FluentValidation;

namespace Dokkan.Api.Contracts.Wishlist;

public class AddWishlistRequestValidator : AbstractValidator<AddWishlistRequest>
{
    public AddWishlistRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId must be greater than zero");
    }
}
