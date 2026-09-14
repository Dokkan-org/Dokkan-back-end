namespace Dokkan.Api.Entities;

public class Review : AuditableEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    public bool IsApproved { get; set; }
    public ApplicationUser User { get; set; } = default!;
    public Product Product { get; set; } = default!;
    public ICollection<ReviewImage> Images { get; set; } = [];
}
