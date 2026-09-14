namespace Dokkan.Api.Entities;

public class StockReservation
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int VariantId { get; set; }
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}
