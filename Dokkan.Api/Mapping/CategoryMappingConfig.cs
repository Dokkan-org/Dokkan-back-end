using Dokkan.Api.Contracts.Category;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class CategoryMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CategoryRequest, Category>()
            .Map(dest => dest.IsActive, _ => true);
    }
}
