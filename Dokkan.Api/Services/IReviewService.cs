using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Reviews;
using Dokkan.Api.Entities;

namespace Dokkan.Api.Services;

public interface IReviewService
{
    Task<Result<PaginatedList<ReviewListResponse>>> GetProductReviewsAsync(int productId, ReviewFilters filters, CancellationToken cancellationToken = default);
    Task<Result<ReviewResponse>> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ReviewResponse>> AddAsync(string userId, AddReviewRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(string userId, int id, UpdateReviewRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(string userId, int id, CancellationToken cancellationToken = default);
    Task<Result> ModerateAsync(int id, bool isApproved, CancellationToken cancellationToken = default);
    Task<Result> UploadImagesAsync(string userId, int reviewId, List<string> imageUrls, CancellationToken cancellationToken = default);
}
