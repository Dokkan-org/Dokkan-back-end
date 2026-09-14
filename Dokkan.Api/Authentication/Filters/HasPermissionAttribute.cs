using Microsoft.AspNetCore.Authorization;

namespace Dokkan.Api.Authentication.Filters;

public class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission)
{
}
