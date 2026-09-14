namespace Dokkan.Api.Contracts.Reviews;

public record ReviewListResponse(
    int Id,
    string UserName,
    int Rating,
    string Title,
    bool IsVerifiedPurchase,
    bool IsApproved,
    DateTime CreatedOn);
