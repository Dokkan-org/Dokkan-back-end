namespace Dokkan.Api.Contracts.Users;

public record UpdateProfileRequest(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Address);
