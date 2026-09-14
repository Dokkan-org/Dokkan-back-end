using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record CartErrors
{
    public static readonly Error NotFound =
        new("Cart.NotFound", "Cart not found", StatusCodes.Status404NotFound);

    public static readonly Error ItemNotFound =
        new("Cart.ItemNotFound", "Cart item not found", StatusCodes.Status404NotFound);

    public static readonly Error VariantNotFound =
        new("Cart.VariantNotFound", "Variant not found", StatusCodes.Status404NotFound);

    public static readonly Error InsufficientStock =
        new("Cart.InsufficientStock", "Insufficient stock for the requested quantity", StatusCodes.Status400BadRequest);

    public static readonly Error InvalidQuantity =
        new("Cart.InvalidQuantity", "Quantity must be greater than zero", StatusCodes.Status400BadRequest);

    public static readonly Error CartEmpty =
        new("Cart.CartEmpty", "Cart is empty", StatusCodes.Status400BadRequest);
}
