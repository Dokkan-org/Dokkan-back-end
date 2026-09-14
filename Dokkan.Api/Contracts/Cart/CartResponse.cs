namespace Dokkan.Api.Contracts.Cart;

public sealed record CartResponse
(
    int Id,
    IReadOnlyList<CartItemResponse> CartItems,
    int TotalItems,
    int TotalPrice
);
