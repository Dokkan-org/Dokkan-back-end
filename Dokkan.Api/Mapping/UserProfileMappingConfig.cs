using Dokkan.Api.Contracts.Users;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class UserProfileMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ApplicationUser, UserProfileResponse>()
            .Map(dest => dest.Roles, src => (IReadOnlyList<string>)new List<string>());

        config.NewConfig<ApplicationUser, UserListResponse>()
            .Map(dest => dest.Roles, src => (IReadOnlyList<string>)new List<string>());

        config.NewConfig<UpdateProfileRequest, ApplicationUser>()
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName, src => src.LastName)
            .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
            .Map(dest => dest.Address, src => src.Address);
    }
}
