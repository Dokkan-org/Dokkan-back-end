using Dokkan.Api.Contracts.Variants;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;


public class VariantMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Variant, VariantResponse>()
            .Map(dest => dest.Price, src => src.OverridePrice ?? src.Product.BasePrice);

        config.NewConfig<VariantRequest, Variant>()
            .Map(dest => dest.IsActive, _ => true)
            // Normalize SKU: trim + uppercase (mirrors service-level normalization)
            .Map(dest => dest.SKU, src => src.SKU.Trim().ToUpperInvariant())
            // Normalize Color: null-coerce whitespace-only values, then trim
            .Map(dest => dest.Color, src =>
                string.IsNullOrWhiteSpace(src.Color) ? null : src.Color.Trim())
            // Normalize Size: null-coerce whitespace-only values, then trim
            .Map(dest => dest.Size, src =>
                string.IsNullOrWhiteSpace(src.Size) ? null : src.Size.Trim());
    }
}
