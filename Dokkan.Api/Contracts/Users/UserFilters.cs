using Dokkan.Api.Contracts.Common;

namespace Dokkan.Api.Contracts.Users;

public record UserFilters : RequestFilters
{
    public bool? IsDisabled { get; init; }
    public string? Role { get; init; }
}
