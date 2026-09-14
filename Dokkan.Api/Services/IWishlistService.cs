using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Wishlist;

namespace Dokkan.Api.Services;

public interface IWishlistService
{
    Task<Result<WishlistResponse>> GetAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result<WishlistItemResponse>> AddItemAsync(string userId, int productId, CancellationToken cancellationToken = default);
    Task<Result> RemoveItemAsync(int itemId, string userId, CancellationToken cancellationToken = default);
    Task<Result> ClearAsync(string userId, CancellationToken cancellationToken = default);
}
