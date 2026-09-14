namespace Dokkan.Api.Contracts.Orders;

public record OrderItemResponse(
    int Id,
    int VariantId,
    int ProductId,
    string ProductName,
    string? Color,
    string? Size,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);
