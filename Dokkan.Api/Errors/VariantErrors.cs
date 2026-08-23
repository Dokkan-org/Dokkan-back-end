using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record VariantErrors
{
    public static readonly Error NotFound =
        new("Variant.NotFound", "Variant not found", StatusCodes.Status404NotFound);

    public static readonly Error DuplicatedSku =
        new("Variant.DuplicatedSku", "Another variant with the same SKU already exists", StatusCodes.Status409Conflict);

    public static readonly Error DuplicatedColorSize =
        new("Variant.DuplicatedColorSize", "Another variant with the same color and size already exists for this product", StatusCodes.Status409Conflict);
}
