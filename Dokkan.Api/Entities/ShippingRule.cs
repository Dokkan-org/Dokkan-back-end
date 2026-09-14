namespace Dokkan.Api.Entities;

public class ShippingRule : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ShippingType Type { get; set; }
    public decimal Value { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxOrderAmount { get; set; }
    public bool IsActive { get; set; }
}
