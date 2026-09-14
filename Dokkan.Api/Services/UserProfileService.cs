using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Users;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dokkan.Api.Services;

public class UserProfileService(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    ApplicationDbContext context) : IUserProfileService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<UserProfileResponse>> GetProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure<UserProfileResponse>(UserErrors.NotFound);

        var roles = await _userManager.GetRolesAsync(user);

        var response = user.Adapt<UserProfileResponse>();
        response = response with { Roles = roles.ToList() };

        return Result.Success(response);
    }

    public async Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        user.Adapt(request);

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var error = result.Errors.First();
            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
        {
            var error = result.Errors.First();
            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        return Result.Success();
    }

    public async Task<Result> ToggleUserStatusAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        user.IsDisabled = !user.IsDisabled;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var error = result.Errors.First();
            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        return Result.Success();
    }

    public async Task<Result> AssignRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        if (!await _roleManager.RoleExistsAsync(roleName))
            return Result.Failure(UserErrors.InvalidRole);

        var result = await _userManager.AddToRoleAsync(user, roleName);

        if (!result.Succeeded)
        {
            var error = result.Errors.First();
            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        return Result.Success();
    }

    public async Task<Result> RemoveRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        if (!await _roleManager.RoleExistsAsync(roleName))
            return Result.Failure(UserErrors.InvalidRole);

        var roles = await _userManager.GetRolesAsync(user);

        var result = await _userManager.RemoveFromRoleAsync(user, roleName);

        if (!result.Succeeded)
        {
            var error = result.Errors.First();
            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        return Result.Success();
    }

    public async Task<Result<PaginatedList<UserListResponse>>> GetAllUsersAsync(UserFilters filters, CancellationToken cancellationToken = default)
    {
        var usersQuery = _userManager.Users.AsNoTracking();

        if (!string.IsNullOrEmpty(filters.SearchValue))
            usersQuery = usersQuery.Where(u =>
                u.Email!.Contains(filters.SearchValue) ||
                u.FirstName.Contains(filters.SearchValue) ||
                u.LastName.Contains(filters.SearchValue));

        if (filters.IsDisabled.HasValue)
            usersQuery = usersQuery.Where(u => u.IsDisabled == filters.IsDisabled.Value);

        var orderedUsers = usersQuery.OrderBy(u => u.Email);

        var pagedUsers = await PaginatedList<ApplicationUser>.CreateAsync(
            orderedUsers, filters.PageSize, filters.PageNumber, cancellationToken);

        var userIds = pagedUsers.Items.Select(u => u.Id).ToList();

        var userRoles = await _context.UserRoles
            .Where(ur => userIds.Contains(ur.UserId))
            .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
            .ToListAsync(cancellationToken);

        var rolesByUser = userRoles
            .GroupBy(ur => ur.UserId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Name!).ToList());

        var userListResponses = pagedUsers.Items.Select(user =>
        {
            var response = user.Adapt<UserListResponse>();
            return response with { Roles = rolesByUser.GetValueOrDefault(user.Id, []) };
        }).ToList();

        var paginatedList = new PaginatedList<UserListResponse>(
            userListResponses, pagedUsers.Count, filters.PageSize, filters.PageNumber);

        return Result.Success(paginatedList);
    }
}
