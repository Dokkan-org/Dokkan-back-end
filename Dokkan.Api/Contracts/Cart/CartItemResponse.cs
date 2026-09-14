using Dokkan.Api.Entities;

namespace Dokkan.Api.Contracts.Cart;

public sealed record CartItemResponse
(
    int Id,
    int Quantity,
    int ProductId,
    int VariantId, 
    int CartId,
    string Color,
    string Size,
    string UnitPrice,
    int TotalPrice
);