using Microsoft.AspNetCore.Identity;

namespace Dokkan.Api.Entities;

public sealed class ApplicationRole : IdentityRole
{
    public ApplicationRole() 
    {
        Id = Guid.CreateVersion7().ToString();
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
        Id = Guid.CreateVersion7().ToString();
    }

    public bool IsDefault { get; set; }
    public bool IsDeleted { get; set; }
}
