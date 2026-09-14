namespace Dokkan.Api.Contracts.Users;

public record UserListResponse(
    string Id,
    string Email,
    string FirstName,
    string LastName,
    bool IsDisabled,
    IReadOnlyList<string> Roles);
