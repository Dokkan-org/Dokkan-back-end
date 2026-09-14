using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Users;
using Dokkan.Api.Entities;

namespace Dokkan.Api.Services;

public interface IUserProfileService
{
    Task<Result<UserProfileResponse>> GetProfileAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
    Task<Result> ToggleUserStatusAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result> AssignRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default);
    Task<Result> RemoveRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<UserListResponse>>> GetAllUsersAsync(UserFilters filters, CancellationToken cancellationToken = default);
}
