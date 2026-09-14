namespace Dokkan.Api.Contracts.Reviews;

public record ReviewResponse(
    int Id,
    int ProductId,
    string UserId,
    string UserName,
    int Rating,
    string Title,
    string Comment,
    bool IsVerifiedPurchase,
    bool IsApproved,
    DateTime CreatedOn,
    IReadOnlyList<ReviewImageResponse> Images);
