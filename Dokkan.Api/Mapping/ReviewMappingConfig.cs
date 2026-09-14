using Dokkan.Api.Contracts.Reviews;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class ReviewMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ReviewImage, ReviewImageResponse>();

        config.NewConfig<Review, ReviewResponse>()
            .Map(dest => dest.UserName, src => src.User != null ? src.User.FirstName + " " + src.User.LastName : string.Empty)
            .Map(dest => dest.Images, src => src.Images);

        config.NewConfig<Review, ReviewListResponse>()
            .Map(dest => dest.UserName, src => src.User != null ? src.User.FirstName + " " + src.User.LastName : string.Empty);
    }
}
