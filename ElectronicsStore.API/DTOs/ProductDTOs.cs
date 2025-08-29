using System.ComponentModel.DataAnnotations;

namespace ElectronicsStore.API.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public bool IsOnSale { get; set; }
    public decimal DiscountPercentage { get; set; }
    public int Stock { get; set; }
    public bool IsLowStock { get; set; }
    public bool IsOutOfStock { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public string MainImageUrl { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public int SoldCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductDetailDto : ProductDto
{
    public string DetailedDescription { get; set; } = string.Empty;
    public decimal? Weight { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
    public string? SeoKeywords { get; set; }
    public int ViewCount { get; set; }
    public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();
    public List<ProductSpecificationDto> Specifications { get; set; } = new List<ProductSpecificationDto>();
    public List<string> Tags { get; set; } = new List<string>();
    public List<ProductDto> RelatedProducts { get; set; } = new List<ProductDto>();
    public RatingDistributionDto RatingDistribution { get; set; } = new RatingDistributionDto();
}

public class CreateProductDto
{
    [Required(ErrorMessage = "Product name is required")]
    [MaxLength(200, ErrorMessage = "Product name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "SKU is required")]
    [MaxLength(50, ErrorMessage = "SKU cannot exceed 50 characters")]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Detailed description cannot exceed 2000 characters")]
    public string DetailedDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 10000000, ErrorMessage = "Price must be between ₹0.01 and ₹1,00,00,000")]
    public decimal Price { get; set; }

    [Range(0.01, 10000000, ErrorMessage = "Sale price must be between ₹0.01 and ₹1,00,00,000")]
    public decimal? SalePrice { get; set; }

    [Required(ErrorMessage = "Stock is required")]
    [Range(0, 100000, ErrorMessage = "Stock must be between 0 and 1,00,000")]
    public int Stock { get; set; }

    [Range(1, 1000, ErrorMessage = "Low stock threshold must be between 1 and 1,000")]
    public int LowStockThreshold { get; set; } = 10;

    [Required(ErrorMessage = "Category is required")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Brand is required")]
    public int BrandId { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
    public bool IsDigital { get; set; } = false;

    [Range(0, 50000, ErrorMessage = "Weight must be between 0 and 50,000 grams")]
    public decimal? Weight { get; set; }

    [Range(0, 5000, ErrorMessage = "Length must be between 0 and 5,000 mm")]
    public decimal? Length { get; set; }

    [Range(0, 5000, ErrorMessage = "Width must be between 0 and 5,000 mm")]
    public decimal? Width { get; set; }

    [Range(0, 5000, ErrorMessage = "Height must be between 0 and 5,000 mm")]
    public decimal? Height { get; set; }

    [MaxLength(200, ErrorMessage = "SEO title cannot exceed 200 characters")]
    public string? SeoTitle { get; set; }

    [MaxLength(500, ErrorMessage = "SEO description cannot exceed 500 characters")]
    public string? SeoDescription { get; set; }

    [MaxLength(200, ErrorMessage = "SEO keywords cannot exceed 200 characters")]
    public string? SeoKeywords { get; set; }

    public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();
    public List<ProductSpecificationDto> Specifications { get; set; } = new List<ProductSpecificationDto>();
    public List<string> Tags { get; set; } = new List<string>();
}

public class UpdateProductDto : CreateProductDto
{
}

public class ProductImageDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
}

public class ProductSpecificationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class ProductSearchDto : BaseSearchDto
{
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsFeatured { get; set; }
    public bool? InStock { get; set; }
    public double? MinRating { get; set; }
    public List<string>? Tags { get; set; }
}



public class ProductDetailsDto : ProductDetailDto
{
    // Already extends ProductDetailDto which has all the required fields
}

public class ProductFilterDto
{
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SearchTerm { get; set; }
    public string SortBy { get; set; } = "CreatedAt";
    public string SortDirection { get; set; } = "desc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool? IsActive { get; set; }
    public bool? InStock { get; set; }
}

public class UpdateProductStockDto
{
    [Required(ErrorMessage = "Stock quantity is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
    public int StockQuantity { get; set; }
    
    [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

public class ProductStatisticsDto
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int InactiveProducts { get; set; }
    public int FeaturedProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int LowStockProducts { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public List<CategoryProductCountDto> ProductsByCategory { get; set; } = new();
    public List<BrandProductCountDto> ProductsByBrand { get; set; } = new();
}

public class CategoryProductCountDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

public class BrandProductCountDto
{
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

public class ProductPriceUpdateDto
{
    [Required(ErrorMessage = "Product ID is required")]
    public int ProductId { get; set; }
    
    [Required(ErrorMessage = "New price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal NewPrice { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "Sale price must be greater than 0")]
    public decimal? NewSalePrice { get; set; }
}

public class ProductPriceHistoryDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public decimal PreviousPrice { get; set; }
    public decimal NewPrice { get; set; }
    public decimal? PreviousSalePrice { get; set; }
    public decimal? NewSalePrice { get; set; }
    public DateTime ChangedAt { get; set; }
    public string ChangedByUserName { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class BrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public string Slug { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
    public int ProductCount { get; set; }
}

public class CreateBrandDto
{
    [Required(ErrorMessage = "Brand name is required")]
    [MaxLength(100, ErrorMessage = "Brand name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string Description { get; set; } = string.Empty;

    public string? LogoUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; } = 0;
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
}

public class UpdateBrandDto : CreateBrandDto
{
}

public class ProductStatsDto
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int InactiveProducts { get; set; }
    public int FeaturedProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int TotalSold { get; set; }
    public double AverageRating { get; set; }
    public List<CategoryStatsDto> CategoryStats { get; set; } = new List<CategoryStatsDto>();
    public List<BrandStatsDto> BrandStats { get; set; } = new List<BrandStatsDto>();
}

public class CategoryStatsDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
}

public class BrandStatsDto
{
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
}

public class RatingDistributionDto
{
    public int OneStar { get; set; }
    public int TwoStar { get; set; }
    public int ThreeStar { get; set; }
    public int FourStar { get; set; }
    public int FiveStar { get; set; }
    public int TotalReviews { get; set; }
    public double AverageRating { get; set; }
}