using Microsoft.AspNetCore.Identity;

namespace Dokkan.Api.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public ApplicationUser()
    {
        Id = Guid.CreateVersion7().ToString();
    }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsDisabled { get; set; }
    public List<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
    public Wishlist? Wishlist { get; set; }
    public ICollection<Review> Reviews { get; set; } = [];
    public string? Address { get; set; }
    public string? ProfileImageUrl { get; set; }
}

