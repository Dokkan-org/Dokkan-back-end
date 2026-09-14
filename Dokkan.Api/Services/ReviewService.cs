using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Reviews;
using Dokkan.Api.Entities;
using Dokkan.Api.Errors;
using Dokkan.Api.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Dokkan.Api.Services;

public class ReviewService(ApplicationDbContext context) : IReviewService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<PaginatedList<ReviewListResponse>>> GetProductReviewsAsync(int productId, ReviewFilters filters, CancellationToken cancellationToken = default)
    {
        IQueryable<Review> query = _context.Reviews
            .Where(r => r.ProductId == productId && r.IsApproved);

        if (filters.MinRating.HasValue)
            query = query.Where(r => r.Rating >= filters.MinRating.Value);

        if (filters.MaxRating.HasValue)
            query = query.Where(r => r.Rating <= filters.MaxRating.Value);

        if (filters.VerifiedOnly == true)
            query = query.Where(r => r.IsVerifiedPurchase);

        if (!string.IsNullOrEmpty(filters.SortColumn))
            query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");

        var source = query.ProjectToType<ReviewListResponse>();

        var reviews = await PaginatedList<ReviewListResponse>.CreateAsync(source, filters.PageSize, filters.PageNumber, cancellationToken);
        return Result.Success(reviews);
    }

    public async Task<Result<ReviewResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        var review = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Images)
            .FirstOrDefaultAsync(r => r.Id == id && r.IsApproved, cancellationToken);

        if (review is null)
            return Result.Failure<ReviewResponse>(ReviewErrors.NotFound);

        var response = review.Adapt<ReviewResponse>();
        return Result.Success(response);
    }

    public async Task<Result<ReviewResponse>> AddAsync(string userId, AddReviewRequest request, CancellationToken cancellationToken = default)
    {
        var productExists = await _context.Products
            .AnyAsync(p => p.Id == request.ProductId && p.IsActive, cancellationToken);

        if (!productExists)
            return Result.Failure<ReviewResponse>(ProductErrors.NotFound);

        var alreadyReviewed = await _context.Reviews
            .AnyAsync(r => r.UserId == userId && r.ProductId == request.ProductId, cancellationToken);

        if (alreadyReviewed)
            return Result.Failure<ReviewResponse>(ReviewErrors.AlreadyReviewed);

        var isVerifiedPurchase = await _context.OrderItems
            .AnyAsync(oi =>
                oi.Order.UserId == userId &&
                oi.Variant.ProductId == request.ProductId &&
                oi.Order.Status == OrderStatus.Delivered, cancellationToken);

        var review = new Review
        {
            UserId = userId,
            ProductId = request.ProductId,
            Rating = request.Rating,
            Title = request.Title,
            Comment = request.Comment,
            IsVerifiedPurchase = isVerifiedPurchase,
            IsApproved = false
        };

        await _context.Reviews.AddAsync(review, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var result = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Images)
            .FirstOrDefaultAsync(r => r.Id == review.Id, cancellationToken);

        var response = result!.Adapt<ReviewResponse>();
        return Result.Success(response);
    }

    public async Task<Result> UpdateAsync(string userId, int id, UpdateReviewRequest request, CancellationToken cancellationToken = default)
    {
        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId, cancellationToken);

        if (review is null)
            return Result.Failure(ReviewErrors.NotFound);

        review.Rating = request.Rating;
        review.Title = request.Title;
        review.Comment = request.Comment;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(string userId, int id, CancellationToken cancellationToken = default)
    {
        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (review is null)
            return Result.Failure(ReviewErrors.NotFound);

        if (review.UserId != userId)
            return Result.Failure(ReviewErrors.Unauthorized);

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ModerateAsync(int id, bool isApproved, CancellationToken cancellationToken = default)
    {
        var review = await _context.Reviews.FindAsync(id);

        if (review is null)
            return Result.Failure(ReviewErrors.NotFound);

        review.IsApproved = isApproved;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UploadImagesAsync(string userId, int reviewId, List<string> imageUrls, CancellationToken cancellationToken = default)
    {
        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId, cancellationToken);

        if (review is null)
            return Result.Failure(ReviewErrors.NotFound);

        var currentImageCount = await _context.ReviewImages
            .CountAsync(ri => ri.ReviewId == reviewId, cancellationToken);

        if (currentImageCount + imageUrls.Count > 5)
            return Result.Failure(ReviewErrors.TooManyImages);

        var images = imageUrls.Select(url => new ReviewImage
        {
            ReviewId = reviewId,
            ImageUrl = url
        }).ToList();

        await _context.ReviewImages.AddRangeAsync(images, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
