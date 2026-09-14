using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Shipping;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Dokkan.Api.Controllers;

[Route("api/admin/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminShippingController(ApplicationDbContext context) : ControllerBase
{
    private readonly ApplicationDbContext _context = context;

    [HttpGet("rules")]
    public async Task<IActionResult> GetAllRules([FromQuery] ShippingRuleFilters filters, CancellationToken cancellationToken)
    {
        var query = _context.ShippingRules.AsNoTracking();

        if (!string.IsNullOrEmpty(filters.SearchValue))
            query = query.Where(r => r.Name.Contains(filters.SearchValue));

        if (!string.IsNullOrEmpty(filters.Type) && Enum.TryParse<ShippingType>(filters.Type, true, out var type))
            query = query.Where(r => r.Type == type);

        if (!string.IsNullOrEmpty(filters.SortColumn))
            query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");

        var result = await query.ProjectToType<ShippingRuleResponse>().ToListAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost("rules")]
    public async Task<IActionResult> CreateRule([FromBody] ShippingRuleRequest request, CancellationToken cancellationToken)
    {
        var rule = request.Adapt<ShippingRule>();
        rule.IsActive = true;

        await _context.ShippingRules.AddAsync(rule, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAllRules), new { id = rule.Id }, rule.Adapt<ShippingRuleResponse>());
    }

    [HttpPut("rules/{id}")]
    public async Task<IActionResult> UpdateRule(int id, [FromBody] ShippingRuleRequest request, CancellationToken cancellationToken)
    {
        var rule = await _context.ShippingRules.FindAsync(id);
        if (rule is null)
            return NotFound();

        request.Adapt(rule);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPut("rules/{id}/toggle-status")]
    public async Task<IActionResult> ToggleRuleStatus(int id, CancellationToken cancellationToken)
    {
        var rule = await _context.ShippingRules.FindAsync(id);
        if (rule is null)
            return NotFound();

        rule.IsActive = !rule.IsActive;
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpGet("tax")]
    public async Task<IActionResult> GetTaxConfig(CancellationToken cancellationToken)
    {
        var taxConfigs = await _context.TaxConfigs
            .AsNoTracking()
            .ProjectToType<TaxConfigResponse>()
            .ToListAsync(cancellationToken);

        return Ok(taxConfigs);
    }

    [HttpPost("tax")]
    public async Task<IActionResult> CreateTaxConfig([FromBody] TaxConfigRequest request, CancellationToken cancellationToken)
    {
        var taxConfig = request.Adapt<TaxConfig>();
        taxConfig.IsActive = true;

        await _context.TaxConfigs.AddAsync(taxConfig, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetTaxConfig), taxConfig.Adapt<TaxConfigResponse>());
    }

    [HttpPut("tax/{id}")]
    public async Task<IActionResult> UpdateTaxConfig(int id, [FromBody] TaxConfigRequest request, CancellationToken cancellationToken)
    {
        var taxConfig = await _context.TaxConfigs.FindAsync(id);
        if (taxConfig is null)
            return NotFound();

        request.Adapt(taxConfig);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPut("tax/{id}/toggle-status")]
    public async Task<IActionResult> ToggleTaxStatus(int id, CancellationToken cancellationToken)
    {
        var taxConfig = await _context.TaxConfigs.FindAsync(id);
        if (taxConfig is null)
            return NotFound();

        taxConfig.IsActive = !taxConfig.IsActive;
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
