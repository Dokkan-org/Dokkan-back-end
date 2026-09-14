using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Cart;
using Dokkan.Api.Extensions;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CartController(ICartService cartService) : ControllerBase
{
    private readonly ICartService _cartService = cartService;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _cartService.GetAsync(userId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _cartService.AddItemAsync(userId, request.VariantId, request.Quantity, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), result.Value)
            : result.ToProblem();
    }

    [HttpPut("items/{id}")]
    public async Task<IActionResult> UpdateItem(int id, [FromBody] UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _cartService.UpdateItemAsync(userId, id, request.Quantity, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpDelete("items/{id}")]
    public async Task<IActionResult> RemoveItem(int id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _cartService.RemoveItemAsync(userId, id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _cartService.ClearAsync(userId, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
