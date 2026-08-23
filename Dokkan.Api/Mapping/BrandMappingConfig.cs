using Dokkan.Api.Contracts.Brand;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class BrandMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<BrandRequest, Brand>()
            .Map(dest => dest.IsActive, _ => true);
    }
}
