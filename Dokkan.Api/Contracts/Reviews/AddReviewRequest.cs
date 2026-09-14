namespace Dokkan.Api.Contracts.Reviews;

public record AddReviewRequest(
    int ProductId,
    int Rating,
    string Title,
    string Comment);
