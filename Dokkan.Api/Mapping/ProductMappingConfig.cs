using Dokkan.Api.Contracts.Products;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class ProductMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductResponse>()
            .Map(dest => dest.Brand, src => src.Brand.Name)
            .Map(dest => dest.Category, src => src.Category.Name);

        config.NewConfig<ProductRequest, Product>()
            .Map(dest => dest.IsActive, _ => true);
    }
}
