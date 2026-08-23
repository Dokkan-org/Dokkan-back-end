using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Products;
using Dokkan.Api.Contracts.Variants;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Dokkan.Api.Services;

public class VariantService(ApplicationDbContext context) : IVariantService
{
    private readonly ApplicationDbContext _context = context;

    

    public async Task<Result<IEnumerable<VariantResponse>>> GetAllAsync(int productId, CancellationToken cancellationToken = default)
    {
        var variants = await _context.Variants
            .AsNoTracking()
            .Where(v => v.ProductId == productId)
            .ProjectToType<VariantResponse>()
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<VariantResponse>>(variants);
    }

    public async Task<Result<IEnumerable<VariantResponse>>> GetAvailableAsync(int productId, CancellationToken cancellationToken = default)
    {
        var variants = await _context.Variants
            .AsNoTracking()
            .Where(v => v.ProductId == productId && v.IsActive)
            .ProjectToType<VariantResponse>()
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<VariantResponse>>(variants);
    }

    public async Task<Result<VariantResponse>> GetAsync(int productId, int variantId, CancellationToken cancellationToken = default)
    {
        var variant = await _context.Variants
            .AsNoTracking()
            .Where(v => v.Id == variantId && v.ProductId == productId && v.IsActive)
            .ProjectToType<VariantResponse>()
            .FirstOrDefaultAsync(cancellationToken);

        if (variant is null)
            return Result.Failure<VariantResponse>(VariantErrors.NotFound);

        return Result.Success(variant);
    }

    public async Task<Result<VariantResponse>> AddAsync(int productId, VariantRequest request, CancellationToken cancellationToken = default)
    {
        var isProductExisted = await _context.Products
            .AnyAsync(x => x.Id == productId && x.IsActive, cancellationToken);

        if (!isProductExisted)
            return Result.Failure<VariantResponse>(ProductErrors.NotFound);

        var normalizedSku = request.SKU.Trim().ToUpperInvariant();
        var normalizedColor = NormalizeOptionalString(request.Color);
        var normalizedSize = NormalizeOptionalString(request.Size);

        var isSkuExisted = await _context.Variants
            .AnyAsync(x => x.SKU == normalizedSku, cancellationToken);

        if (isSkuExisted)
            return Result.Failure<VariantResponse>(VariantErrors.DuplicatedSku);

        var isColorSizeExisted = await _context.Variants
            .AnyAsync(x => x.ProductId == productId && 
                           x.Color == normalizedColor && 
                           x.Size == normalizedSize, cancellationToken);

        if (isColorSizeExisted)
            return Result.Failure<VariantResponse>(VariantErrors.DuplicatedColorSize);

        var variant = request.Adapt<Variant>();
        variant.ProductId = productId;

        await _context.Variants.AddAsync(variant, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Variants
            .AsNoTracking()
            .Where(v => v.Id == variant.Id)
            .ProjectToType<VariantResponse>()
            .SingleAsync(cancellationToken);

        return Result.Success(response);
    }

    public async Task<Result> UpdateAsync(int productId, int variantId, VariantRequest request, CancellationToken cancellationToken = default)
    {
        var variant = await _context.Variants
            .Where(v => v.Id == variantId && v.ProductId == productId)
            .SingleOrDefaultAsync(cancellationToken);

        if (variant is null)
            return Result.Failure(VariantErrors.NotFound);

        var normalizedSku = request.SKU.Trim().ToUpperInvariant();
        var normalizedColor = NormalizeOptionalString(request.Color);
        var normalizedSize = NormalizeOptionalString(request.Size);

        var isSkuTaken = await _context.Variants
            .AnyAsync(x => x.SKU == normalizedSku && x.Id != variantId, cancellationToken);

        if (isSkuTaken)
            return Result.Failure(VariantErrors.DuplicatedSku);

        var isColorSizeTaken = await _context.Variants
            .AnyAsync(x => x.ProductId == productId &&
                           x.Id != variantId &&
                           x.Color == normalizedColor &&
                           x.Size == normalizedSize, cancellationToken);

        if (isColorSizeTaken)
            return Result.Failure(VariantErrors.DuplicatedColorSize);

        request.Adapt(variant);

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> ToggleStatusAsync(int productId, int variantId, CancellationToken cancellationToken = default)
    {
        var variant = await _context.Variants
            .Where(v => v.Id == variantId && v.ProductId == productId)
            .SingleOrDefaultAsync(cancellationToken);

        if (variant is null)
            return Result.Failure(VariantErrors.NotFound);

        variant.IsActive = !variant.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static string? NormalizeOptionalString(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
