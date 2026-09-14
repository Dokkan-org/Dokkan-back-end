namespace Dokkan.Api.Entities;

public class Variant : AuditableEntity
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? Size { get; set; }
    public decimal? OverridePrice { get; set; }
    public bool IsActive { get; set; }
    public Product Product { get; set; } = default!;
    public ICollection<CartItems> CartItems { get; set; } = [];
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

