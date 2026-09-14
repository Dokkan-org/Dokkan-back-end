using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record WishlistErrors
{
    public static readonly Error NotFound =
        new("Wishlist.NotFound", "Wishlist not found", StatusCodes.Status404NotFound);

    public static readonly Error ItemNotFound =
        new("Wishlist.ItemNotFound", "Wishlist item not found", StatusCodes.Status404NotFound);

    public static readonly Error AlreadyExists =
        new("Wishlist.AlreadyExists", "Product already in wishlist", StatusCodes.Status409Conflict);

    public static readonly Error ProductNotFound =
        new("Wishlist.ProductNotFound", "Product not found", StatusCodes.Status404NotFound);
}
