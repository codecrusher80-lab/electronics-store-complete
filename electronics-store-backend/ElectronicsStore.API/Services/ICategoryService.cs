using ElectronicsStore.API.DTOs;

namespace ElectronicsStore.API.Services;

/// <summary>
/// Category service interface for managing product categories in the electronics store
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Get all categories with optional hierarchical structure
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <param name="hierarchical">Return in hierarchical parent-child structure</param>
    /// <returns>List of categories</returns>
    Task<List<CategoryDto>> GetCategoriesAsync(bool includeInactive = false, bool hierarchical = false);

    /// <summary>
    /// Get category by ID with optional product information
    /// </summary>
    /// <param name="id">Category ID</param>
    /// <param name="includeProducts">Include products in the category</param>
    /// <param name="productsPage">Page number for products</param>
    /// <param name="productsPageSize">Products per page</param>
    /// <returns>Category details or null if not found</returns>
    Task<CategoryDetailsDto?> GetCategoryByIdAsync(int id, bool includeProducts = false, int productsPage = 1, int productsPageSize = 20);

    /// <summary>
    /// Create a new category
    /// </summary>
    /// <param name="createCategoryDto">Category creation data</param>
    /// <param name="createdById">ID of the user creating the category</param>
    /// <returns>Created category or null if failed</returns>
    Task<CategoryDto?> CreateCategoryAsync(CreateCategoryDto createCategoryDto, int createdById);

    /// <summary>
    /// Update an existing category
    /// </summary>
    /// <param name="id">Category ID</param>
    /// <param name="updateCategoryDto">Category update data</param>
    /// <param name="updatedById">ID of the user updating the category</param>
    /// <returns>Updated category or null if not found</returns>
    Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto, int updatedById);

    /// <summary>
    /// Delete a category (soft delete with validation)
    /// </summary>
    /// <param name="id">Category ID</param>
    /// <param name="deletedById">ID of the user deleting the category</param>
    /// <returns>True if deleted successfully, false otherwise</returns>
    Task<bool> DeleteCategoryAsync(int id, int deletedById);

    /// <summary>
    /// Get category tree structure for hierarchical display
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Hierarchical category tree</returns>
    Task<List<CategoryTreeDto>> GetCategoryTreeAsync(bool includeInactive = false);

    /// <summary>
    /// Get parent categories (root level categories with no parent)
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>List of parent categories</returns>
    Task<List<CategoryDto>> GetParentCategoriesAsync(bool includeInactive = false);

    /// <summary>
    /// Get subcategories of a specific parent category
    /// </summary>
    /// <param name="parentId">Parent category ID</param>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>List of subcategories</returns>
    Task<List<CategoryDto>> GetSubcategoriesAsync(int parentId, bool includeInactive = false);

    /// <summary>
    /// Search categories by name or description
    /// </summary>
    /// <param name="query">Search query</param>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Search results</returns>
    Task<List<CategoryDto>> SearchCategoriesAsync(string query, bool includeInactive = false);

    /// <summary>
    /// Get categories with product counts
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Categories with product counts</returns>
    Task<List<CategoryWithCountDto>> GetCategoriesWithProductCountAsync(bool includeInactive = false);

    /// <summary>
    /// Reorder categories by updating sort order
    /// </summary>
    /// <param name="categoryOrders">List of category ID and sort order pairs</param>
    /// <param name="updatedById">ID of the user making the changes</param>
    /// <returns>True if reordered successfully</returns>
    Task<bool> ReorderCategoriesAsync(List<CategoryOrderDto> categoryOrders, int updatedById);

    /// <summary>
    /// Get category breadcrumbs for navigation
    /// </summary>
    /// <param name="categoryId">Category ID</param>
    /// <returns>List of breadcrumb items from root to current category</returns>
    Task<List<CategoryBreadcrumbDto>> GetCategoryBreadcrumbsAsync(int categoryId);

    /// <summary>
    /// Get category statistics for dashboard
    /// </summary>
    /// <returns>Category statistics</returns>
    Task<CategoryStatisticsDto> GetCategoryStatisticsAsync();

    /// <summary>
    /// Get categories by level in hierarchy
    /// </summary>
    /// <param name="level">Hierarchy level (0 = root, 1 = first level children, etc.)</param>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Categories at specified level</returns>
    Task<List<CategoryDto>> GetCategoriesByLevelAsync(int level, bool includeInactive = false);

    /// <summary>
    /// Move category to different parent
    /// </summary>
    /// <param name="categoryId">Category ID to move</param>
    /// <param name="newParentId">New parent category ID (null for root level)</param>
    /// <param name="updatedById">ID of the user making the change</param>
    /// <returns>True if moved successfully</returns>
    Task<bool> MoveCategoryAsync(int categoryId, int? newParentId, int updatedById);

    /// <summary>
    /// Validate category hierarchy to prevent circular references
    /// </summary>
    /// <param name="categoryId">Category ID</param>
    /// <param name="parentId">Proposed parent ID</param>
    /// <returns>True if hierarchy is valid</returns>
    Task<bool> ValidateCategoryHierarchyAsync(int categoryId, int? parentId);

    /// <summary>
    /// Get category path from root to specified category
    /// </summary>
    /// <param name="categoryId">Category ID</param>
    /// <returns>Category path as string (e.g., "Electronics > Laptops > Gaming")</returns>
    Task<string> GetCategoryPathAsync(int categoryId);

    /// <summary>
    /// Get popular categories based on product sales
    /// </summary>
    /// <param name="count">Number of categories to return</param>
    /// <param name="fromDate">Optional start date for sales data</param>
    /// <param name="toDate">Optional end date for sales data</param>
    /// <returns>Popular categories ordered by sales</returns>
    Task<List<CategoryWithCountDto>> GetPopularCategoriesAsync(int count = 10, DateTime? fromDate = null, DateTime? toDate = null);

    /// <summary>
    /// Merge categories by moving all products from source to target
    /// </summary>
    /// <param name="sourceCategoryId">Source category ID (will be deleted)</param>
    /// <param name="targetCategoryId">Target category ID (receives all products)</param>
    /// <param name="updatedById">ID of the user performing the merge</param>
    /// <returns>True if merged successfully</returns>
    Task<bool> MergeCategoriesAsync(int sourceCategoryId, int targetCategoryId, int updatedById);

    /// <summary>
    /// Get category suggestions based on product name or description
    /// </summary>
    /// <param name="productName">Product name</param>
    /// <param name="productDescription">Product description</param>
    /// <param name="maxSuggestions">Maximum number of suggestions</param>
    /// <returns>Suggested categories</returns>
    Task<List<CategoryDto>> GetCategorySuggestionsAsync(string productName, string? productDescription = null, int maxSuggestions = 5);

    /// <summary>
    /// Bulk update category status
    /// </summary>
    /// <param name="categoryIds">List of category IDs</param>
    /// <param name="isActive">New active status</param>
    /// <param name="updatedById">ID of the user making the changes</param>
    /// <returns>Number of categories updated</returns>
    Task<int> BulkUpdateCategoryStatusAsync(List<int> categoryIds, bool isActive, int updatedById);
}