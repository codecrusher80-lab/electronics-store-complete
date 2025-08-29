using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ElectronicsStore.API.DTOs;
using ElectronicsStore.API.Services;
using System.Security.Claims;

namespace ElectronicsStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("Api")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    /// <summary>
    /// Get all products with filtering, sorting, and pagination
    /// </summary>
    /// <param name="categoryId">Filter by category ID</param>
    /// <param name="brandId">Filter by brand ID</param>
    /// <param name="minPrice">Minimum price filter (₹)</param>
    /// <param name="maxPrice">Maximum price filter (₹)</param>
    /// <param name="searchTerm">Search term for product name/description</param>
    /// <param name="sortBy">Sort by field (Name, Price, CreatedAt, Rating)</param>
    /// <param name="sortDirection">Sort direction (asc, desc)</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <param name="isActive">Filter by active status</param>
    /// <param name="inStock">Filter by stock availability</param>
    /// <returns>Paginated list of products</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PaginatedResultDto<ProductDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto<PaginatedResultDto<ProductDto>>>> GetProducts(
        [FromQuery] int? categoryId = null,
        [FromQuery] int? brandId = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string sortBy = "CreatedAt",
        [FromQuery] string sortDirection = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool? isActive = null,
        [FromQuery] bool? inStock = null)
    {
        try
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ApiResponseDto<PaginatedResultDto<ProductDto>>
                {
                    Success = false,
                    Message = "Invalid pagination parameters. Page must be >= 1, PageSize must be between 1 and 100."
                });
            }

            var filter = new ProductFilterDto
            {
                CategoryId = categoryId,
                BrandId = brandId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDirection = sortDirection,
                Page = page,
                PageSize = pageSize,
                IsActive = isActive,
                InStock = inStock
            };

            var result = await _productService.GetProductsAsync(filter);

            return Ok(new ApiResponseDto<PaginatedResultDto<ProductDto>>
            {
                Success = true,
                Message = "Products retrieved successfully",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving products");
            
            return StatusCode(500, new ApiResponseDto<PaginatedResultDto<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving products"
            });
        }
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Product details</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<ProductDetailsDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<ProductDetailsDto>>> GetProduct(int id)
    {
        try
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound(new ApiResponseDto<ProductDetailsDto>
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            return Ok(new ApiResponseDto<ProductDetailsDto>
            {
                Success = true,
                Message = "Product retrieved successfully",
                Data = product
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving product {ProductId}", id);
            
            return StatusCode(500, new ApiResponseDto<ProductDetailsDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the product"
            });
        }
    }

    /// <summary>
    /// Create a new product (Admin/Manager only)
    /// </summary>
    /// <param name="createProductDto">Product creation data</param>
    /// <returns>Created product</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto<ProductDto>), 201)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto<ProductDto>>> CreateProduct([FromBody] CreateProductDto createProductDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<ProductDto>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var product = await _productService.CreateProductAsync(createProductDto, userId.Value);

            _logger.LogInformation("Product created successfully: {ProductId} by user: {UserId}", product.Id, userId.Value);

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, new ApiResponseDto<ProductDto>
            {
                Success = true,
                Message = "Product created successfully",
                Data = product
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating product");
            
            return StatusCode(500, new ApiResponseDto<ProductDto>
            {
                Success = false,
                Message = "An error occurred while creating the product"
            });
        }
    }

    /// <summary>
    /// Update product (Admin/Manager only)
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="updateProductDto">Product update data</param>
    /// <returns>Updated product</returns>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto<ProductDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<ProductDto>>> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<ProductDto>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var product = await _productService.UpdateProductAsync(id, updateProductDto, userId.Value);

            if (product == null)
            {
                return NotFound(new ApiResponseDto<ProductDto>
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            _logger.LogInformation("Product updated successfully: {ProductId} by user: {UserId}", id, userId.Value);

            return Ok(new ApiResponseDto<ProductDto>
            {
                Success = true,
                Message = "Product updated successfully",
                Data = product
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating product {ProductId}", id);
            
            return StatusCode(500, new ApiResponseDto<ProductDto>
            {
                Success = false,
                Message = "An error occurred while updating the product"
            });
        }
    }

    /// <summary>
    /// Delete product (Admin only)
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Success message</returns>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> DeleteProduct(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var success = await _productService.DeleteProductAsync(id, userId.Value);

            if (!success)
            {
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            _logger.LogInformation("Product deleted successfully: {ProductId} by user: {UserId}", id, userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Product deleted successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting product {ProductId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while deleting the product"
            });
        }
    }

    /// <summary>
    /// Get featured products
    /// </summary>
    /// <param name="count">Number of featured products to return (default: 10, max: 50)</param>
    /// <returns>List of featured products</returns>
    [HttpGet("featured")]
    [ProducesResponseType(typeof(ApiResponseDto<List<ProductDto>>), 200)]
    public async Task<ActionResult<ApiResponseDto<List<ProductDto>>>> GetFeaturedProducts([FromQuery] int count = 10)
    {
        try
        {
            if (count < 1 || count > 50)
            {
                count = 10; // Default to 10 if invalid
            }

            var products = await _productService.GetFeaturedProductsAsync(count);

            return Ok(new ApiResponseDto<List<ProductDto>>
            {
                Success = true,
                Message = "Featured products retrieved successfully",
                Data = products
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving featured products");
            
            return StatusCode(500, new ApiResponseDto<List<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving featured products"
            });
        }
    }

    /// <summary>
    /// Get products by category
    /// </summary>
    /// <param name="categoryId">Category ID</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <returns>Products in the category</returns>
    [HttpGet("category/{categoryId:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<PaginatedResultDto<ProductDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<PaginatedResultDto<ProductDto>>>> GetProductsByCategory(
        int categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ApiResponseDto<PaginatedResultDto<ProductDto>>
                {
                    Success = false,
                    Message = "Invalid pagination parameters"
                });
            }

            var result = await _productService.GetProductsByCategoryAsync(categoryId, page, pageSize);

            return Ok(new ApiResponseDto<PaginatedResultDto<ProductDto>>
            {
                Success = true,
                Message = "Products retrieved successfully",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving products for category {CategoryId}", categoryId);
            
            return StatusCode(500, new ApiResponseDto<PaginatedResultDto<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving products"
            });
        }
    }

    /// <summary>
    /// Search products
    /// </summary>
    /// <param name="query">Search query</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <returns>Search results</returns>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponseDto<PaginatedResultDto<ProductDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto<PaginatedResultDto<ProductDto>>>> SearchProducts(
        [FromQuery] string query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest(new ApiResponseDto<PaginatedResultDto<ProductDto>>
                {
                    Success = false,
                    Message = "Search query is required"
                });
            }

            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ApiResponseDto<PaginatedResultDto<ProductDto>>
                {
                    Success = false,
                    Message = "Invalid pagination parameters"
                });
            }

            var result = await _productService.SearchProductsAsync(query, page, pageSize);

            return Ok(new ApiResponseDto<PaginatedResultDto<ProductDto>>
            {
                Success = true,
                Message = "Search results retrieved successfully",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching products with query: {Query}", query);
            
            return StatusCode(500, new ApiResponseDto<PaginatedResultDto<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while searching products"
            });
        }
    }

    /// <summary>
    /// Get related products
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="count">Number of related products (default: 5, max: 20)</param>
    /// <returns>Related products</returns>
    [HttpGet("{id:int}/related")]
    [ProducesResponseType(typeof(ApiResponseDto<List<ProductDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<List<ProductDto>>>> GetRelatedProducts(int id, [FromQuery] int count = 5)
    {
        try
        {
            if (count < 1 || count > 20)
            {
                count = 5; // Default to 5 if invalid
            }

            var products = await _productService.GetRelatedProductsAsync(id, count);

            return Ok(new ApiResponseDto<List<ProductDto>>
            {
                Success = true,
                Message = "Related products retrieved successfully",
                Data = products
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving related products for {ProductId}", id);
            
            return StatusCode(500, new ApiResponseDto<List<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving related products"
            });
        }
    }

    /// <summary>
    /// Update product stock (Admin/Manager only)
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="updateStockDto">Stock update data</param>
    /// <returns>Success message</returns>
    [HttpPatch("{id:int}/stock")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> UpdateProductStock(int id, [FromBody] UpdateProductStockDto updateStockDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var success = await _productService.UpdateProductStockAsync(id, updateStockDto.StockQuantity, userId.Value);

            if (!success)
            {
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            _logger.LogInformation("Product stock updated: {ProductId} to {StockQuantity} by user: {UserId}", 
                id, updateStockDto.StockQuantity, userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Product stock updated successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating stock for product {ProductId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while updating product stock"
            });
        }
    }

    #region Private Methods

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
        {
            return userId;
        }
        return null;
    }

    #endregion
}