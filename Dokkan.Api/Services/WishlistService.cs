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
        var wishlist = await _context.Wishlists
            .AsNoTracking()
            .Include(w => w.WishlistItems)
                .ThenInclude(wi => wi.Product)
            .Where(w => w.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);

        if (wishlist is null)
            return Result.Failure<WishlistResponse>(WishlistErrors.NotFound);

        var response = new WishlistResponse(
            wishlist.Id,
            wishlist.UserId,
            wishlist.WishlistItems
                .Select(wi => new WishlistItemResponse(
                    wi.Id,
                    wi.ProductId,
                    wi.Product.Name,
                    string.Empty,
                    wi.Product.BasePrice,
                    wishlist.CreatedOn))
                .ToList(),
            wishlist.CreatedOn);

        return Result.Success(response);
    }

    public async Task<Result<WishlistItemResponse>> AddItemAsync(string userId, int productId, CancellationToken cancellationToken = default)
    {
        var productExists = await _context.Products
            .AnyAsync(p => p.Id == productId && p.IsActive, cancellationToken);

        if (!productExists)
            return Result.Failure<WishlistItemResponse>(WishlistErrors.ProductNotFound);

        var wishlist = await _context.Wishlists
            .Include(w => w.WishlistItems)
            .FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);

        if (wishlist is null)
        {
            wishlist = new Wishlist { UserId = userId };
            await _context.Wishlists.AddAsync(wishlist, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var alreadyExists = wishlist.WishlistItems
            .Any(wi => wi.ProductId == productId);

        if (alreadyExists)
            return Result.Failure<WishlistItemResponse>(WishlistErrors.AlreadyExists);

        var wishlistItem = new WishlistItem
        {
            WishlistId = wishlist.Id,
            ProductId = productId
        };

        await _context.WishlistItems.AddAsync(wishlistItem, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

        var response = new WishlistItemResponse(
            wishlistItem.Id,
            wishlistItem.ProductId,
            product!.Name,
            string.Empty,
            product.BasePrice,
            wishlist.CreatedOn);

        return Result.Success(response);
    }

    public async Task<Result> RemoveItemAsync(int itemId, string userId, CancellationToken cancellationToken = default)
    {
        var wishlistItem = await _context.WishlistItems
            .Include(wi => wi.Wishlist)
            .FirstOrDefaultAsync(wi => wi.Id == itemId && wi.Wishlist.UserId == userId, cancellationToken);

        if (wishlistItem is null)
            return Result.Failure(WishlistErrors.NotFound);

        _context.WishlistItems.Remove(wishlistItem);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ClearAsync(string userId, CancellationToken cancellationToken = default)
    {
        var wishlist = await _context.Wishlists
            .Include(w => w.WishlistItems)
            .FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);

        if (wishlist is null)
            return Result.Success();

        _context.WishlistItems.RemoveRange(wishlist.WishlistItems);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
