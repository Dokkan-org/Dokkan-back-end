namespace Dokkan.Api.Contracts.Users;

public record UserProfileResponse(
    string Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Address,
    string? ProfileImageUrl,
    bool IsDisabled,
    IReadOnlyList<string> Roles);
