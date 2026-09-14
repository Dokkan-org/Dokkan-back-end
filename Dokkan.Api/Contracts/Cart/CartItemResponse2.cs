namespace Dokkan.Api.Contracts.Cart;

public sealed record CartItemResponse2(
    int Id,
    int Quantity,
    int VariantId,
    int ProductId,
    string ProductName,
    string? Color,
    string? Size,
    decimal UnitPrice,
    decimal TotalPrice);
