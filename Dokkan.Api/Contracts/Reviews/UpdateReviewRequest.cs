namespace Dokkan.Api.Contracts.Reviews;

public record UpdateReviewRequest(
    int Rating,
    string Title,
    string Comment);
