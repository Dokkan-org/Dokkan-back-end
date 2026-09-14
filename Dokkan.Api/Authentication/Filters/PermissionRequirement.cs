using Microsoft.AspNetCore.Authorization;

namespace Dokkan.Api.Authentication.Filters;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}
