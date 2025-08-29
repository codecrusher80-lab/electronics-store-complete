using ElectronicsStore.API.DTOs;

namespace ElectronicsStore.API.Services;

/// <summary>
/// Product service interface for managing products in the electronics store
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Get products with filtering, sorting, and pagination
    /// </summary>
    /// <param name="filter">Product filter criteria</param>
    /// <returns>Paginated product results</returns>
    Task<PaginatedResultDto<ProductDto>> GetProductsAsync(ProductFilterDto filter);

    /// <summary>
    /// Get product by ID with full details
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Product details or null if not found</returns>
    Task<ProductDetailsDto?> GetProductByIdAsync(int id);

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <param name="createProductDto">Product creation data</param>
    /// <param name="createdById">ID of the user creating the product</param>
    /// <returns>Created product</returns>
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto, int createdById);

    /// <summary>
    /// Update an existing product
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="updateProductDto">Product update data</param>
    /// <param name="updatedById">ID of the user updating the product</param>
    /// <returns>Updated product or null if not found</returns>
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto, int updatedById);

    /// <summary>
    /// Delete a product (soft delete)
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="deletedById">ID of the user deleting the product</param>
    /// <returns>True if deleted successfully, false otherwise</returns>
    Task<bool> DeleteProductAsync(int id, int deletedById);

    /// <summary>
    /// Get featured products
    /// </summary>
    /// <param name="count">Number of featured products to return</param>
    /// <returns>List of featured products</returns>
    Task<List<ProductDto>> GetFeaturedProductsAsync(int count = 10);

    /// <summary>
    /// Get products by category
    /// </summary>
    /// <param name="categoryId">Category ID</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Paginated products in category</returns>
    Task<PaginatedResultDto<ProductDto>> GetProductsByCategoryAsync(int categoryId, int page = 1, int pageSize = 20);

    /// <summary>
    /// Search products by name, description, or tags
    /// </summary>
    /// <param name="query">Search query</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Paginated search results</returns>
    Task<PaginatedResultDto<ProductDto>> SearchProductsAsync(string query, int page = 1, int pageSize = 20);

    /// <summary>
    /// Get related products based on category, tags, or purchase history
    /// </summary>
    /// <param name="productId">Base product ID</param>
    /// <param name="count">Number of related products to return</param>
    /// <returns>List of related products</returns>
    Task<List<ProductDto>> GetRelatedProductsAsync(int productId, int count = 5);

    /// <summary>
    /// Update product stock quantity
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="stockQuantity">New stock quantity</param>
    /// <param name="updatedById">ID of the user updating stock</param>
    /// <returns>True if updated successfully, false otherwise</returns>
    Task<bool> UpdateProductStockAsync(int productId, int stockQuantity, int updatedById);

    /// <summary>
    /// Get products with low stock
    /// </summary>
    /// <param name="threshold">Stock threshold (default: 10)</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Products with low stock</returns>
    Task<PaginatedResultDto<ProductDto>> GetLowStockProductsAsync(int threshold = 10, int page = 1, int pageSize = 20);

    /// <summary>
    /// Get product statistics
    /// </summary>
    /// <param name="categoryId">Optional category filter</param>
    /// <param name="fromDate">Optional start date filter</param>
    /// <param name="toDate">Optional end date filter</param>
    /// <returns>Product statistics</returns>
    Task<ProductStatisticsDto> GetProductStatisticsAsync(int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null);

    /// <summary>
    /// Get top-selling products
    /// </summary>
    /// <param name="count">Number of products to return</param>
    /// <param name="fromDate">Optional start date filter</param>
    /// <param name="toDate">Optional end date filter</param>
    /// <returns>Top-selling products</returns>
    Task<List<ProductDto>> GetTopSellingProductsAsync(int count = 10, DateTime? fromDate = null, DateTime? toDate = null);

    /// <summary>
    /// Get recently added products
    /// </summary>
    /// <param name="count">Number of products to return</param>
    /// <returns>Recently added products</returns>
    Task<List<ProductDto>> GetRecentProductsAsync(int count = 10);

    /// <summary>
    /// Update product featured status
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="isFeatured">Featured status</param>
    /// <param name="updatedById">ID of the user updating the status</param>
    /// <returns>True if updated successfully, false otherwise</returns>
    Task<bool> UpdateProductFeaturedStatusAsync(int productId, bool isFeatured, int updatedById);

    /// <summary>
    /// Bulk update product prices
    /// </summary>
    /// <param name="priceUpdates">List of product price updates</param>
    /// <param name="updatedById">ID of the user updating prices</param>
    /// <returns>Number of products updated</returns>
    Task<int> BulkUpdateProductPricesAsync(List<ProductPriceUpdateDto> priceUpdates, int updatedById);

    /// <summary>
    /// Get product price history
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="fromDate">Optional start date</param>
    /// <param name="toDate">Optional end date</param>
    /// <returns>Product price history</returns>
    Task<List<ProductPriceHistoryDto>> GetProductPriceHistoryAsync(int productId, DateTime? fromDate = null, DateTime? toDate = null);
}