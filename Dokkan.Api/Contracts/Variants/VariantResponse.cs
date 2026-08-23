namespace Dokkan.Api.Contracts.Variants;

public record VariantResponse(
    int Id,
    int ProductId,
    string SKU,
    string? Color,
    string? Size,
    decimal Price,
    decimal? OverridePrice,
    bool IsActive
);
