namespace Dokkan.Api.Entities;

public class ReviewImage
{
    public int Id { get; set; }
    public int ReviewId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public Review Review { get; set; } = default!;
}
