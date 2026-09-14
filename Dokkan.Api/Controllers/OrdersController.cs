using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Orders;
using Dokkan.Api.Extensions;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _orderService.CreateFromCartAsync(userId, request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
            : result.ToProblem();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _orderService.GetAsync(userId, id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] OrderFilters filters, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _orderService.GetUserOrdersAsync(userId, filters, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _orderService.CancelAsync(userId, id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
