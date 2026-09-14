using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Wishlist;
using Dokkan.Api.Extensions;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WishlistController(IWishlistService wishlistService) : ControllerBase
{
    private readonly IWishlistService _wishlistService = wishlistService;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _wishlistService.GetAsync(userId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddWishlistRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _wishlistService.AddItemAsync(userId, request.ProductId, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), result.Value)
            : result.ToProblem();
    }

    [HttpDelete("items/{id}")]
    public async Task<IActionResult> RemoveItem(int id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _wishlistService.RemoveItemAsync(id, userId, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _wishlistService.ClearAsync(userId, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
