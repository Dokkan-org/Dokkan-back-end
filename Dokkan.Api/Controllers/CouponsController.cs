using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Coupons;
using Dokkan.Api.Extensions;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CouponsController(ICouponService couponService) : ControllerBase
{
    private readonly ICouponService _couponService = couponService;

    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] ValidateCouponRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId()!;
        var result = await _couponService.ValidateAsync(userId, request.Code, request.OrderTotal, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
