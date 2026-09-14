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
            .Map(dest => dest.SKU, src => src.SKU.Trim().ToUpperInvariant())
            .Map(dest => dest.Color, src =>
                string.IsNullOrWhiteSpace(src.Color) ? null : src.Color.Trim())
            .Map(dest => dest.Size, src =>
                string.IsNullOrWhiteSpace(src.Size) ? null : src.Size.Trim());
    }
}
