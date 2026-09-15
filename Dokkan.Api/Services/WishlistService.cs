using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Wishlist;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Dokkan.Api.Services;

public class WishlistService(ApplicationDbContext context) : IWishlistService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<WishlistResponse>> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        var response = await _context.Wishlists
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .Select(w => new WishlistResponse(
                w.Id,
                w.UserId,
                w.WishlistItems
                    .Select(wi => new WishlistItemResponse(
                        wi.Id,
                        wi.ProductId,
                        wi.Product.Name,
                        string.Empty,
                        wi.Product.BasePrice)) 
                    .ToList(),
                w.CreatedOn))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
            return Result.Failure<WishlistResponse>(WishlistErrors.NotFound);

        return Result.Success(response);
    }

    public async Task<Result<WishlistItemResponse>> AddItemAsync(string userId, int productId, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive, cancellationToken);

        if (product is null)
            return Result.Failure<WishlistItemResponse>(WishlistErrors.ProductNotFound);

        var wishlist = await _context.Wishlists
            .FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);

        if (wishlist is null)
        {
            wishlist = new Wishlist { UserId = userId };
            await _context.Wishlists.AddAsync(wishlist, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var alreadyExists = await _context.WishlistItems
            .AnyAsync(wi =>wi.WishlistId == wishlist.Id && wi.ProductId == productId,cancellationToken);

        if (alreadyExists)
            return Result.Failure<WishlistItemResponse>(WishlistErrors.AlreadyExists);

        var wishlistItem = new WishlistItem
        {
            WishlistId = wishlist.Id,
            ProductId = productId
        };

        await _context.WishlistItems.AddAsync(wishlistItem, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new WishlistItemResponse(
            wishlistItem.Id,
            wishlistItem.ProductId,
            product!.Name,
            string.Empty,
            product.BasePrice);

        return Result.Success(response);
    }

    public async Task<Result> RemoveItemAsync(int itemId, string userId, CancellationToken cancellationToken = default)
    {
        var wishlistItem = await _context.WishlistItems
            .FirstOrDefaultAsync(wi => wi.Id == itemId && wi.Wishlist.UserId == userId, cancellationToken);

        if (wishlistItem is null)
            return Result.Failure(WishlistErrors.NotFound);

        _context.WishlistItems.Remove(wishlistItem);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ClearAsync(string userId, CancellationToken cancellationToken = default)
    {
        var wishlistId = await _context.Wishlists
            .Where(w=>w.UserId == userId)
            .Select(w =>(int?) w.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (wishlistId is null)
            return Result.Success();

        await _context.WishlistItems.
            Where(wi=> wi.WishlistId == wishlistId)
            .ExecuteDeleteAsync(cancellationToken);

        return Result.Success();
    }
}
