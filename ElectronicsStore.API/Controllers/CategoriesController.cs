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
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(ICategoryService categoryService, ILogger<CategoriesController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }

    /// <summary>
    /// Get all categories with optional hierarchical structure
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <param name="hierarchical">Return categories in hierarchical structure with parent-child relationships</param>
    /// <returns>List of categories</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<List<CategoryDto>>), 200)]
    public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetCategories(
        [FromQuery] bool includeInactive = false,
        [FromQuery] bool hierarchical = false)
    {
        try
        {
            var categories = await _categoryService.GetCategoriesAsync(includeInactive, hierarchical);

            return Ok(new ApiResponseDto<List<CategoryDto>>
            {
                Success = true,
                Message = "Categories retrieved successfully",
                Data = categories
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving categories");
            
            return StatusCode(500, new ApiResponseDto<List<CategoryDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving categories"
            });
        }
    }

    /// <summary>
    /// Get category by ID
    /// </summary>
    /// <param name="id">Category ID</param>
    /// <param name="includeProducts">Include products in the category</param>
    /// <param name="productsPage">Page number for products (default: 1)</param>
    /// <param name="productsPageSize">Products per page (default: 20, max: 100)</param>
    /// <returns>Category details</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<CategoryDetailsDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<CategoryDetailsDto>>> GetCategory(
        int id,
        [FromQuery] bool includeProducts = false,
        [FromQuery] int productsPage = 1,
        [FromQuery] int productsPageSize = 20)
    {
        try
        {
            if (includeProducts && (productsPage < 1 || productsPageSize < 1 || productsPageSize > 100))
            {
                return BadRequest(new ApiResponseDto<CategoryDetailsDto>
                {
                    Success = false,
                    Message = "Invalid pagination parameters for products"
                });
            }

            var category = await _categoryService.GetCategoryByIdAsync(id, includeProducts, productsPage, productsPageSize);

            if (category == null)
            {
                return NotFound(new ApiResponseDto<CategoryDetailsDto>
                {
                    Success = false,
                    Message = "Category not found"
                });
            }

            return Ok(new ApiResponseDto<CategoryDetailsDto>
            {
                Success = true,
                Message = "Category retrieved successfully",
                Data = category
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving category {CategoryId}", id);
            
            return StatusCode(500, new ApiResponseDto<CategoryDetailsDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the category"
            });
        }
    }

    /// <summary>
    /// Create a new category (Admin/Manager only)
    /// </summary>
    /// <param name="createCategoryDto">Category creation data</param>
    /// <returns>Created category</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto<CategoryDto>), 201)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto<CategoryDto>>> CreateCategory([FromBody] CreateCategoryDto createCategoryDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<CategoryDto>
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

            var category = await _categoryService.CreateCategoryAsync(createCategoryDto, userId.Value);

            if (category == null)
            {
                return BadRequest(new ApiResponseDto<CategoryDto>
                {
                    Success = false,
                    Message = "Failed to create category. Please check if the category name already exists or parent category is valid."
                });
            }

            _logger.LogInformation("Category created successfully: {CategoryId} by user: {UserId}", category.Id, userId.Value);

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, new ApiResponseDto<CategoryDto>
            {
                Success = true,
                Message = "Category created successfully",
                Data = category
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating category");
            
            return StatusCode(500, new ApiResponseDto<CategoryDto>
            {
                Success = false,
                Message = "An error occurred while creating the category"
            });
        }
    }

    /// <summary>
    /// Update category (Admin/Manager only)
    /// </summary>
    /// <param name="id">Category ID</param>
    /// <param name="updateCategoryDto">Category update data</param>
    /// <returns>Updated category</returns>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto<CategoryDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<CategoryDto>>> UpdateCategory(int id, [FromBody] UpdateCategoryDto updateCategoryDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<CategoryDto>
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

            var category = await _categoryService.UpdateCategoryAsync(id, updateCategoryDto, userId.Value);

            if (category == null)
            {
                return NotFound(new ApiResponseDto<CategoryDto>
                {
                    Success = false,
                    Message = "Category not found or update failed"
                });
            }

            _logger.LogInformation("Category updated successfully: {CategoryId} by user: {UserId}", id, userId.Value);

            return Ok(new ApiResponseDto<CategoryDto>
            {
                Success = true,
                Message = "Category updated successfully",
                Data = category
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating category {CategoryId}", id);
            
            return StatusCode(500, new ApiResponseDto<CategoryDto>
            {
                Success = false,
                Message = "An error occurred while updating the category"
            });
        }
    }

    /// <summary>
    /// Delete category (Admin only)
    /// </summary>
    /// <param name="id">Category ID</param>
    /// <returns>Success message</returns>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> DeleteCategory(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var success = await _categoryService.DeleteCategoryAsync(id, userId.Value);

            if (!success)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Category not found or cannot be deleted (may have products or subcategories)"
                });
            }

            _logger.LogInformation("Category deleted successfully: {CategoryId} by user: {UserId}", id, userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Category deleted successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting category {CategoryId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while deleting the category"
            });
        }
    }

    /// <summary>
    /// Get category tree structure
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Hierarchical category tree</returns>
    [HttpGet("tree")]
    [ProducesResponseType(typeof(ApiResponseDto<List<CategoryTreeDto>>), 200)]
    public async Task<ActionResult<ApiResponseDto<List<CategoryTreeDto>>>> GetCategoryTree([FromQuery] bool includeInactive = false)
    {
        try
        {
            var categoryTree = await _categoryService.GetCategoryTreeAsync(includeInactive);

            return Ok(new ApiResponseDto<List<CategoryTreeDto>>
            {
                Success = true,
                Message = "Category tree retrieved successfully",
                Data = categoryTree
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving category tree");
            
            return StatusCode(500, new ApiResponseDto<List<CategoryTreeDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving category tree"
            });
        }
    }

    /// <summary>
    /// Get parent categories (root level categories)
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>List of parent categories</returns>
    [HttpGet("parents")]
    [ProducesResponseType(typeof(ApiResponseDto<List<CategoryDto>>), 200)]
    public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetParentCategories([FromQuery] bool includeInactive = false)
    {
        try
        {
            var categories = await _categoryService.GetParentCategoriesAsync(includeInactive);

            return Ok(new ApiResponseDto<List<CategoryDto>>
            {
                Success = true,
                Message = "Parent categories retrieved successfully",
                Data = categories
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving parent categories");
            
            return StatusCode(500, new ApiResponseDto<List<CategoryDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving parent categories"
            });
        }
    }

    /// <summary>
    /// Get subcategories of a parent category
    /// </summary>
    /// <param name="parentId">Parent category ID</param>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>List of subcategories</returns>
    [HttpGet("{parentId:int}/subcategories")]
    [ProducesResponseType(typeof(ApiResponseDto<List<CategoryDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetSubcategories(int parentId, [FromQuery] bool includeInactive = false)
    {
        try
        {
            var subcategories = await _categoryService.GetSubcategoriesAsync(parentId, includeInactive);

            return Ok(new ApiResponseDto<List<CategoryDto>>
            {
                Success = true,
                Message = "Subcategories retrieved successfully",
                Data = subcategories
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving subcategories for category {CategoryId}", parentId);
            
            return StatusCode(500, new ApiResponseDto<List<CategoryDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving subcategories"
            });
        }
    }

    /// <summary>
    /// Search categories by name
    /// </summary>
    /// <param name="query">Search query</param>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Search results</returns>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponseDto<List<CategoryDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> SearchCategories(
        [FromQuery] string query,
        [FromQuery] bool includeInactive = false)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest(new ApiResponseDto<List<CategoryDto>>
                {
                    Success = false,
                    Message = "Search query is required"
                });
            }

            var categories = await _categoryService.SearchCategoriesAsync(query, includeInactive);

            return Ok(new ApiResponseDto<List<CategoryDto>>
            {
                Success = true,
                Message = "Search results retrieved successfully",
                Data = categories
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching categories with query: {Query}", query);
            
            return StatusCode(500, new ApiResponseDto<List<CategoryDto>>
            {
                Success = false,
                Message = "An error occurred while searching categories"
            });
        }
    }

    /// <summary>
    /// Get categories with product count
    /// </summary>
    /// <param name="includeInactive">Include inactive categories</param>
    /// <returns>Categories with product counts</returns>
    [HttpGet("with-counts")]
    [ProducesResponseType(typeof(ApiResponseDto<List<CategoryWithCountDto>>), 200)]
    public async Task<ActionResult<ApiResponseDto<List<CategoryWithCountDto>>>> GetCategoriesWithCounts([FromQuery] bool includeInactive = false)
    {
        try
        {
            var categories = await _categoryService.GetCategoriesWithProductCountAsync(includeInactive);

            return Ok(new ApiResponseDto<List<CategoryWithCountDto>>
            {
                Success = true,
                Message = "Categories with counts retrieved successfully",
                Data = categories
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving categories with counts");
            
            return StatusCode(500, new ApiResponseDto<List<CategoryWithCountDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving categories with counts"
            });
        }
    }

    /// <summary>
    /// Reorder categories (Admin/Manager only)
    /// </summary>
    /// <param name="reorderDto">Category reorder data</param>
    /// <returns>Success message</returns>
    [HttpPost("reorder")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto>> ReorderCategories([FromBody] ReorderCategoriesDto reorderDto)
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

            var success = await _categoryService.ReorderCategoriesAsync(reorderDto.CategoryOrders, userId.Value);

            if (!success)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Failed to reorder categories"
                });
            }

            _logger.LogInformation("Categories reordered successfully by user: {UserId}", userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Categories reordered successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while reordering categories");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while reordering categories"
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