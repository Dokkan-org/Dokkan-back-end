namespace Dokkan.Api.Entities;

public class CartItems
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public int VariantId { get; set; }
    public int CartId { get; set; }
    public Cart Cart { get; set; } = default!;
    public Variant Variant { get; set; } = default!;
}
