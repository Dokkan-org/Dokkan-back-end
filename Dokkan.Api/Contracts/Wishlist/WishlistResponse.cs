namespace Dokkan.Api.Contracts.Wishlist;

public record WishlistResponse(
    int Id,
    string UserId,
    IReadOnlyList<WishlistItemResponse> Items,
    DateTime CreatedOn);
