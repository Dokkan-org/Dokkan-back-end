namespace Dokkan.Api.Contracts.Wishlist;

public record WishlistItemResponse(
    int Id,
    int ProductId,
    string ProductName,
    string ProductImage,
    decimal BasePrice,
    DateTime CreatedOn);
