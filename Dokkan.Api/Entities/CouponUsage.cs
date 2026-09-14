namespace Dokkan.Api.Entities;

public class CouponUsage
{
    public int Id { get; set; }
    public int CouponId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public DateTime UsedOn { get; set; } = DateTime.UtcNow;
    public Coupon Coupon { get; set; } = default!;
}
