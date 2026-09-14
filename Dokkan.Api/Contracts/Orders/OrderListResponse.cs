namespace Dokkan.Api.Contracts.Orders;

public record OrderListResponse(
    int Id,
    string Status,
    decimal Total,
    int ItemCount,
    DateTime CreatedOn);
