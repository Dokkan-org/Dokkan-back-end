using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Cart;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Dokkan.Api.Services;

public interface ICartService
{
    Task<Result<CartResponse2>> GetAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result<CartItemResponse2>> AddItemAsync(string userId, int variantId, int quantity, CancellationToken cancellationToken = default);
    Task<Result<CartItemResponse2>> UpdateItemAsync(string userId, int itemId, int quantity, CancellationToken cancellationToken = default);
    Task<Result> RemoveItemAsync(string userId, int itemId, CancellationToken cancellationToken = default);
    Task<Result> ClearAsync(string userId, CancellationToken cancellationToken = default);
}
