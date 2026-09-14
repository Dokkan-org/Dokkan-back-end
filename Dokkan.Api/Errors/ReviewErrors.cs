using Dokkan.Api.Abstractions;

namespace Dokkan.Api.Errors;

public record ReviewErrors
{
    public static readonly Error NotFound =
        new("Review.NotFound", "Review not found", StatusCodes.Status404NotFound);

    public static readonly Error AlreadyReviewed =
        new("Review.AlreadyReviewed", "You have already reviewed this product", StatusCodes.Status409Conflict);

    public static readonly Error NotVerifiedPurchase =
        new("Review.NotVerifiedPurchase", "Only verified purchasers can leave reviews", StatusCodes.Status403Forbidden);

    public static readonly Error Unauthorized =
        new("Review.Unauthorized", "You are not authorized to modify this review", StatusCodes.Status403Forbidden);

    public static readonly Error InvalidRating =
        new("Review.InvalidRating", "Rating must be between 1 and 5", StatusCodes.Status400BadRequest);

    public static readonly Error TooManyImages =
        new("Review.TooManyImages", "Maximum 5 images allowed per review", StatusCodes.Status400BadRequest);
}
