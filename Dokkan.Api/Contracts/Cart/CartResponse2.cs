namespace Dokkan.Api.Contracts.Cart;

public sealed record CartResponse2(
    int Id,
    IReadOnlyList<CartItemResponse2> Items,
    int TotalItems,
    decimal TotalPrice);
