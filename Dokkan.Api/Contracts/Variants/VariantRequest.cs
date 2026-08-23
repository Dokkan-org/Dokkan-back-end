namespace Dokkan.Api.Contracts.Variants;

public record VariantRequest(
    string SKU,
    string? Color,
    string? Size,
    decimal? OverridePrice
);
