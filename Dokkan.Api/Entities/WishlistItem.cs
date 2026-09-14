namespace Dokkan.Api.Entities;

public class WishlistItem
{
    public int Id { get; set; }
    public int WishlistId { get; set; }
    public int ProductId { get; set; }
    public Wishlist Wishlist { get; set; } = default!;
    public Product Product { get; set; } = default!;
}
