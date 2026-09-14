using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Reviews;
using Dokkan.Api.Extensions;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    private readonly IReviewService _reviewService = reviewService;

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetProductReviews(int productId, [FromQuery] ReviewFilters filters, CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetProductReviewsAsync(productId, filters, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Add([FromBody] AddReviewRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _reviewService.AddAsync(userId, request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateReviewRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _reviewService.UpdateAsync(userId, id, request, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _reviewService.DeleteAsync(userId, id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
