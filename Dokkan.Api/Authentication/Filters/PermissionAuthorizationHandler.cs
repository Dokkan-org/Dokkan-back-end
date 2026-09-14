using Dokkan.Api.Abstractions.Consts;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace Dokkan.Api.Authentication.Filters;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var user = context.User.Identity;

        if (user is null || !user.IsAuthenticated)
            return Task.CompletedTask;

        var permissionClaim = context.User.Claims
            .FirstOrDefault(x => x.Type == Permissions.Type);

        if (permissionClaim is null)
            return Task.CompletedTask;

        var permissions = JsonSerializer.Deserialize<List<string>>(permissionClaim.Value);

        if (permissions is not null && permissions.Contains(requirement.Permission))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
