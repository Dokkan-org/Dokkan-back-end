namespace Dokkan.Api.Entities;

public class Wishlist : AuditableEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ICollection<WishlistItem> WishlistItems { get; set; } = [];
    public ApplicationUser User { get; set; } = default!;
}
