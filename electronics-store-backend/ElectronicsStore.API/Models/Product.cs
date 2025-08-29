using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicsStore.API.Models;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string DetailedDescription { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? SalePrice { get; set; }

    [Required]
    public int Stock { get; set; }

    public int LowStockThreshold { get; set; } = 10;

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int BrandId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    public bool IsDigital { get; set; } = false;

    // Physical attributes
    [Column(TypeName = "decimal(8,2)")]
    public decimal? Weight { get; set; } // in grams

    [Column(TypeName = "decimal(8,2)")]
    public decimal? Length { get; set; } // in mm

    [Column(TypeName = "decimal(8,2)")]
    public decimal? Width { get; set; } // in mm

    [Column(TypeName = "decimal(8,2)")]
    public decimal? Height { get; set; } // in mm

    // SEO fields
    [MaxLength(200)]
    public string? SeoTitle { get; set; }

    [MaxLength(500)]
    public string? SeoDescription { get; set; }

    [MaxLength(200)]
    public string? SeoKeywords { get; set; }

    // Tracking fields
    public int ViewCount { get; set; } = 0;
    public int SoldCount { get; set; } = 0;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Category Category { get; set; } = null!;
    public virtual Brand Brand { get; set; } = null!;
    public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public virtual ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
    public virtual ICollection<ProductTag> Tags { get; set; } = new List<ProductTag>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public virtual ICollection<Wishlist> WishlistItems { get; set; } = new List<Wishlist>();

    // Calculated properties
    [NotMapped]
    public decimal CurrentPrice => SalePrice ?? Price;

    [NotMapped]
    public bool IsOnSale => SalePrice.HasValue && SalePrice < Price;

    [NotMapped]
    public decimal DiscountPercentage => IsOnSale ? Math.Round(((Price - SalePrice!.Value) / Price) * 100, 2) : 0;

    [NotMapped]
    public bool IsLowStock => Stock <= LowStockThreshold;

    [NotMapped]
    public bool IsOutOfStock => Stock <= 0;

    [NotMapped]
    public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;

    [NotMapped]
    public int ReviewCount => Reviews.Count;

    [NotMapped]
    public string MainImageUrl => Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl ?? 
                                  Images.FirstOrDefault()?.ImageUrl ?? 
                                  "/images/placeholder-product.jpg";
}