using Dokkan.Api.Contracts.Wishlist;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class WishlistMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<WishlistItem, WishlistItemResponse>()
            .Map(dest => dest.ProductName, src => src.Product.Name)
            .Map(dest => dest.ProductImage, src => string.Empty)
            .Map(dest => dest.BasePrice, src => src.Product.BasePrice);
    }
}
