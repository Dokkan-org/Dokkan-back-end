namespace Dokkan.Api.Entities;

public class Cart:AuditableEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ICollection<CartItems> CartItems { get; set; } = [];
    public ApplicationUser User { get; set; } = default!;
}
