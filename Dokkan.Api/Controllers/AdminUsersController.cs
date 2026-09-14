using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Users;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/admin/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminUsersController(IUserProfileService userProfileService) : ControllerBase
{
    private readonly IUserProfileService _userProfileService = userProfileService;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] UserFilters filters, CancellationToken cancellationToken)
    {
        var result = await _userProfileService.GetAllUsersAsync(filters, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
    {
        var result = await _userProfileService.GetProfileAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("{id}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(string id, [FromBody] ToggleUserStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _userProfileService.ToggleUserStatusAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("{id}/roles")]
    public async Task<IActionResult> AssignRole(string id, [FromBody] AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var result = await _userProfileService.AssignRoleAsync(id, request.RoleName, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("{id}/roles/{roleName}")]
    public async Task<IActionResult> RemoveRole(string id, string roleName, CancellationToken cancellationToken)
    {
        var result = await _userProfileService.RemoveRoleAsync(id, roleName, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
