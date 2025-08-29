using System.ComponentModel.DataAnnotations;

namespace ElectronicsStore.API.DTOs;

/// <summary>
/// Category data transfer object
/// </summary>
public class CategoryDto
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [StringLength(200)]
    public string? IconUrl { get; set; }
    
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    
    public int? ParentCategoryId { get; set; }
    
    public string? ParentCategoryName { get; set; }
    
    public bool IsActive { get; set; }
    
    public int SortOrder { get; set; }
    
    [StringLength(150)]
    public string? MetaTitle { get; set; }
    
    [StringLength(300)]
    public string? MetaDescription { get; set; }
    
    [StringLength(200)]
    public string? MetaKeywords { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? UpdatedAt { get; set; }
    
    public List<CategoryDto>? Children { get; set; }
}

/// <summary>
/// Category details with additional information
/// </summary>
public class CategoryDetailsDto : CategoryDto
{
    public PaginatedResultDto<ProductDto>? Products { get; set; }
    
    public int TotalProducts { get; set; }
    
    public int TotalSubcategories { get; set; }
    
    public List<CategoryDto>? Breadcrumbs { get; set; }
}

/// <summary>
/// Create category data transfer object
/// </summary>
public class CreateCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Url]
    [StringLength(200)]
    public string? IconUrl { get; set; }
    
    [Url]
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    
    public int? ParentCategoryId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int SortOrder { get; set; } = 0;
    
    [StringLength(150)]
    public string? MetaTitle { get; set; }
    
    [StringLength(300)]
    public string? MetaDescription { get; set; }
    
    [StringLength(200)]
    public string? MetaKeywords { get; set; }
}

/// <summary>
/// Update category data transfer object
/// </summary>
public class UpdateCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Url]
    [StringLength(200)]
    public string? IconUrl { get; set; }
    
    [Url]
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    
    public int? ParentCategoryId { get; set; }
    
    public bool IsActive { get; set; }
    
    public int SortOrder { get; set; }
    
    [StringLength(150)]
    public string? MetaTitle { get; set; }
    
    [StringLength(300)]
    public string? MetaDescription { get; set; }
    
    [StringLength(200)]
    public string? MetaKeywords { get; set; }
}

/// <summary>
/// Category tree node for hierarchical display
/// </summary>
public class CategoryTreeDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string? IconUrl { get; set; }
    
    public string? ImageUrl { get; set; }
    
    public bool IsActive { get; set; }
    
    public int SortOrder { get; set; }
    
    public int ProductCount { get; set; }
    
    public List<CategoryTreeDto> Children { get; set; } = new();
    
    public int Level { get; set; }
    
    public string Path { get; set; } = string.Empty;
}

/// <summary>
/// Category with product count
/// </summary>
public class CategoryWithCountDto : CategoryDto
{
    public int ProductCount { get; set; }
    
    public int ActiveProductCount { get; set; }
    
    public int SubcategoryCount { get; set; }
}

/// <summary>
/// Category filter options
/// </summary>
public class CategoryFilterDto
{
    public string? Name { get; set; }
    
    public int? ParentCategoryId { get; set; }
    
    public bool? IsActive { get; set; }
    
    public int Page { get; set; } = 1;
    
    public int PageSize { get; set; } = 20;
    
    public string SortBy { get; set; } = "SortOrder";
    
    public string SortDirection { get; set; } = "asc";
}

/// <summary>
/// Category order information for reordering
/// </summary>
public class CategoryOrderDto
{
    [Required]
    public int CategoryId { get; set; }
    
    [Range(0, int.MaxValue)]
    public int SortOrder { get; set; }
    
    public int? ParentCategoryId { get; set; }
}

/// <summary>
/// Reorder categories request
/// </summary>
public class ReorderCategoriesDto
{
    [Required]
    [MinLength(1)]
    public List<CategoryOrderDto> CategoryOrders { get; set; } = new();
}

/// <summary>
/// Category statistics
/// </summary>
public class CategoryStatisticsDto
{
    public int TotalCategories { get; set; }
    
    public int ActiveCategories { get; set; }
    
    public int InactiveCategories { get; set; }
    
    public int ParentCategories { get; set; }
    
    public int Subcategories { get; set; }
    
    public int CategoriesWithProducts { get; set; }
    
    public int EmptyCategories { get; set; }
    
    public List<CategoryWithCountDto> TopCategoriesByProducts { get; set; } = new();
    
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// Category breadcrumb item
/// </summary>
public class CategoryBreadcrumbDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Url { get; set; } = string.Empty;
    
    public int Level { get; set; }
}