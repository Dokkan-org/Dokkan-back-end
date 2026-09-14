using Dokkan.Api.Contracts.Cart;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class CartMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CartItems, CartItemResponse2>()
            .Map(dest => dest.ProductName, src => src.Variant.Product.Name)
            .Map(dest => dest.ProductId, src => src.Variant.ProductId)
            .Map(dest => dest.Color, src => src.Variant.Color)
            .Map(dest => dest.Size, src => src.Variant.Size)
            .Map(dest => dest.UnitPrice, src => src.Variant.OverridePrice ?? src.Variant.Product.BasePrice)
            .Map(dest => dest.TotalPrice, src => (src.Variant.OverridePrice ?? src.Variant.Product.BasePrice) * src.Quantity);
    }
}
