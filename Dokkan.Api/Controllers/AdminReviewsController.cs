using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Reviews;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/admin/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminReviewsController(IReviewService reviewService) : ControllerBase
{
    private readonly IReviewService _reviewService = reviewService;

    [HttpPut("{id}/moderate")]
    public async Task<IActionResult> Moderate(int id, [FromBody] ModerateReviewRequest request, CancellationToken cancellationToken)
    {
        var result = await _reviewService.ModerateAsync(id, request.IsApproved, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}

public record ModerateReviewRequest(bool IsApproved);
