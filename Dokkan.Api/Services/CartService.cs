using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Cart;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Dokkan.Api.Services;

public class CartService(ApplicationDbContext context) : ICartService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<CartResponse2>> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var items = await _context.CartItems
            .Where(ci => ci.CartId == cart.Id)
            .Include(ci => ci.Variant)
                .ThenInclude(v => v.Product)
            .ProjectToType<CartItemResponse2>()
            .ToListAsync(cancellationToken);

        var totalPrice = items.Sum(i => i.TotalPrice);

        return Result.Success(new CartResponse2(cart.Id, items, items.Count, totalPrice));
    }

    public async Task<Result<CartItemResponse2>> AddItemAsync(string userId, int variantId, int quantity, CancellationToken cancellationToken = default)
    {
        var variant = await _context.Variants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == variantId && v.IsActive, cancellationToken);

        if (variant is null)
            return Result.Failure<CartItemResponse2>(CartErrors.VariantNotFound);

        var reservedQuantity = await _context.StockReservations
            .Where(sr => sr.VariantId == variantId && sr.IsActive && sr.ExpiresAt > DateTime.UtcNow)
            .SumAsync(sr => sr.Quantity, cancellationToken);

        if (reservedQuantity >= quantity)
            return Result.Failure<CartItemResponse2>(CartErrors.InsufficientStock);

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.VariantId == variantId, cancellationToken);

        if (existingItem is not null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            existingItem = new CartItems
            {
                CartId = cart.Id,
                VariantId = variantId,
                Quantity = quantity
            };
            await _context.CartItems.AddAsync(existingItem, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var cartItem = await _context.CartItems
            .Include(ci => ci.Variant)
                .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(ci => ci.Id == existingItem.Id, cancellationToken);

        return Result.Success(cartItem!.Adapt<CartItemResponse2>());
    }

    public async Task<Result<CartItemResponse2>> UpdateItemAsync(string userId, int itemId, int quantity, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);

        var item = await _context.CartItems
            .Include(ci => ci.Variant)
                .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(ci => ci.Id == itemId && ci.CartId == cart.Id, cancellationToken);

        if (item is null)
            return Result.Failure<CartItemResponse2>(CartErrors.ItemNotFound);

        item.Quantity = quantity;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(item.Adapt<CartItemResponse2>());
    }

    public async Task<Result> RemoveItemAsync(string userId, int itemId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);

        var item = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == itemId && ci.CartId == cart.Id, cancellationToken);

        if (item is null)
            return Result.Failure(CartErrors.ItemNotFound);

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ClearAsync(string userId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);

        var items = await _context.CartItems
            .Where(ci => ci.CartId == cart.Id)
            .ToListAsync(cancellationToken);

        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task<Cart> GetOrCreateCartAsync(string userId, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            await _context.Carts.AddAsync(cart, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return cart;
    }
}
