using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Coupons;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Dokkan.Api.Services;

public interface ICouponService
{
    Task<Result<ValidateCouponResponse>> ValidateAsync(string userId, string code, decimal orderTotal, CancellationToken cancellationToken = default);
    Task<Result> ApplyAsync(string userId, string code, int orderId, decimal orderTotal, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<CouponResponse>>> GetAllAsync(RequestFilters filters, CancellationToken cancellationToken = default);
    Task<Result<CouponResponse>> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CouponResponse>> CreateAsync(CouponRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, CouponRequest request, CancellationToken cancellationToken = default);
    Task<Result> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
}
