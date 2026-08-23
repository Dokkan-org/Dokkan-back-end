using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Variants;
using Dokkan.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dokkan.Api.Controllers;

[Route("api/products/{productId}/[controller]")]
[ApiController]
public class VariantsController(IVariantService variantService) : ControllerBase
{
    private readonly IVariantService _variantService = variantService;

    [HttpGet]
    public async Task<IActionResult> GetAll(int productId, CancellationToken cancellationToken)
    {
        var result = await _variantService.GetAllAsync(productId, cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable(int productId, CancellationToken cancellationToken)
    {
        var result = await _variantService.GetAvailableAsync(productId, cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("{variantId}")]
    public async Task<IActionResult> Get(int productId, int variantId, CancellationToken cancellationToken)
    {
        var result = await _variantService.GetAsync(productId, variantId, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId, [FromBody] VariantRequest request, CancellationToken cancellationToken)
    {
        var result = await _variantService.AddAsync(productId, request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { productId, variantId = result.Value.Id }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{variantId}")]
    public async Task<IActionResult> Update(int productId, int variantId, [FromBody] VariantRequest request, CancellationToken cancellationToken)
    {
        var result = await _variantService.UpdateAsync(productId, variantId, request, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }

    [HttpPut("{variantId}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int productId, int variantId, CancellationToken cancellationToken)
    {
        var result = await _variantService.ToggleStatusAsync(productId, variantId, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }
}
