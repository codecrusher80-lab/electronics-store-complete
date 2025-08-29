using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ElectronicsStore.API.Models;

public class ApplicationUser : IdentityUser<int>
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(15)]
    public string? Phone { get; set; }

    public DateTime DateOfBirth { get; set; }

    [MaxLength(10)]
    public string? Gender { get; set; }

    public bool IsActive { get; set; } = true;

    public bool EmailVerified { get; set; } = false;

    public bool PhoneVerified { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    [MaxLength(100)]
    public string? ProfilePicture { get; set; }

    // Two-factor authentication
    public bool TwoFactorEnabled { get; set; } = false;

    // Security settings
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime? LastFailedLogin { get; set; }

    // Navigation properties
    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public virtual ICollection<Wishlist> WishlistItems { get; set; } = new List<Wishlist>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    // Helper property for full name
    public string FullName => $"{FirstName} {LastName}".Trim();
}