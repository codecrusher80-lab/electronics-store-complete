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
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    /// <summary>
    /// Get user's orders with pagination
    /// </summary>
    /// <param name="status">Filter by order status</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <returns>User's orders</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PaginatedResultDto<OrderDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto<PaginatedResultDto<OrderDto>>>> GetOrders(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ApiResponseDto<PaginatedResultDto<OrderDto>>
                {
                    Success = false,
                    Message = "Invalid pagination parameters. Page must be >= 1, PageSize must be between 1 and 100."
                });
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _orderService.GetUserOrdersAsync(userId.Value, status, page, pageSize);

            return Ok(new ApiResponseDto<PaginatedResultDto<OrderDto>>
            {
                Success = true,
                Message = "Orders retrieved successfully",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving orders");
            
            return StatusCode(500, new ApiResponseDto<PaginatedResultDto<OrderDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving orders"
            });
        }
    }

    /// <summary>
    /// Get all orders (Admin/Manager only)
    /// </summary>
    /// <param name="status">Filter by order status</param>
    /// <param name="userId">Filter by user ID</param>
    /// <param name="fromDate">Filter orders from date</param>
    /// <param name="toDate">Filter orders to date</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <returns>All orders</returns>
    [HttpGet("all")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto<PaginatedResultDto<OrderDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto<PaginatedResultDto<OrderDto>>>> GetAllOrders(
        [FromQuery] string? status = null,
        [FromQuery] int? userId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ApiResponseDto<PaginatedResultDto<OrderDto>>
                {
                    Success = false,
                    Message = "Invalid pagination parameters"
                });
            }

            var filter = new OrderFilterDto
            {
                Status = status,
                UserId = userId,
                FromDate = fromDate,
                ToDate = toDate,
                Page = page,
                PageSize = pageSize
            };

            var result = await _orderService.GetAllOrdersAsync(filter);

            return Ok(new ApiResponseDto<PaginatedResultDto<OrderDto>>
            {
                Success = true,
                Message = "Orders retrieved successfully",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving all orders");
            
            return StatusCode(500, new ApiResponseDto<PaginatedResultDto<OrderDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving orders"
            });
        }
    }

    /// <summary>
    /// Get order by ID
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order details</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<OrderDetailsDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto<OrderDetailsDto>>> GetOrder(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();
            
            if (userId == null)
            {
                return Unauthorized();
            }

            var order = await _orderService.GetOrderByIdAsync(id, userId.Value, userRole);

            if (order == null)
            {
                return NotFound(new ApiResponseDto<OrderDetailsDto>
                {
                    Success = false,
                    Message = "Order not found or access denied"
                });
            }

            return Ok(new ApiResponseDto<OrderDetailsDto>
            {
                Success = true,
                Message = "Order retrieved successfully",
                Data = order
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving order {OrderId}", id);
            
            return StatusCode(500, new ApiResponseDto<OrderDetailsDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the order"
            });
        }
    }

    /// <summary>
    /// Create a new order
    /// </summary>
    /// <param name="createOrderDto">Order creation data</param>
    /// <returns>Created order</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseDto<OrderDto>), 201)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto<OrderDto>>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<OrderDto>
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

            var order = await _orderService.CreateOrderAsync(createOrderDto, userId.Value);

            if (order == null)
            {
                return BadRequest(new ApiResponseDto<OrderDto>
                {
                    Success = false,
                    Message = "Unable to create order. Please check item availability and try again."
                });
            }

            _logger.LogInformation("Order created successfully: {OrderId} for user: {UserId}", order.Id, userId.Value);

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new ApiResponseDto<OrderDto>
            {
                Success = true,
                Message = "Order created successfully",
                Data = order
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating order");
            
            return StatusCode(500, new ApiResponseDto<OrderDto>
            {
                Success = false,
                Message = "An error occurred while creating the order"
            });
        }
    }

    /// <summary>
    /// Update order status (Admin/Manager only)
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="updateOrderStatusDto">Order status update data</param>
    /// <returns>Success message</returns>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto updateOrderStatusDto)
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

            var success = await _orderService.UpdateOrderStatusAsync(id, updateOrderStatusDto.Status, 
                updateOrderStatusDto.Notes, userId.Value);

            if (!success)
            {
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "Order not found or status update not allowed"
                });
            }

            _logger.LogInformation("Order status updated: {OrderId} to {Status} by user: {UserId}", 
                id, updateOrderStatusDto.Status, userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Order status updated successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating order status for {OrderId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while updating order status"
            });
        }
    }

    /// <summary>
    /// Cancel order
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="cancelOrderDto">Cancellation reason</param>
    /// <returns>Success message</returns>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> CancelOrder(int id, [FromBody] CancelOrderDto cancelOrderDto)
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
            var userRole = GetCurrentUserRole();
            
            if (userId == null)
            {
                return Unauthorized();
            }

            var success = await _orderService.CancelOrderAsync(id, cancelOrderDto.Reason, userId.Value, userRole);

            if (!success)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Order cannot be cancelled at this time"
                });
            }

            _logger.LogInformation("Order cancelled: {OrderId} by user: {UserId} with reason: {Reason}", 
                id, userId.Value, cancelOrderDto.Reason);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Order cancelled successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while cancelling order {OrderId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while cancelling the order"
            });
        }
    }

    /// <summary>
    /// Get order tracking information
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order tracking details</returns>
    [HttpGet("{id:int}/tracking")]
    [ProducesResponseType(typeof(ApiResponseDto<OrderTrackingDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto<OrderTrackingDto>>> GetOrderTracking(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();
            
            if (userId == null)
            {
                return Unauthorized();
            }

            var tracking = await _orderService.GetOrderTrackingAsync(id, userId.Value, userRole);

            if (tracking == null)
            {
                return NotFound(new ApiResponseDto<OrderTrackingDto>
                {
                    Success = false,
                    Message = "Order tracking not found or access denied"
                });
            }

            return Ok(new ApiResponseDto<OrderTrackingDto>
            {
                Success = true,
                Message = "Order tracking retrieved successfully",
                Data = tracking
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving order tracking for {OrderId}", id);
            
            return StatusCode(500, new ApiResponseDto<OrderTrackingDto>
            {
                Success = false,
                Message = "An error occurred while retrieving order tracking"
            });
        }
    }

    /// <summary>
    /// Add tracking information (Admin/Manager only)
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="addTrackingDto">Tracking information</param>
    /// <returns>Success message</returns>
    [HttpPost("{id:int}/tracking")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> AddOrderTracking(int id, [FromBody] AddOrderTrackingDto addTrackingDto)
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

            var success = await _orderService.AddOrderTrackingAsync(id, addTrackingDto, userId.Value);

            if (!success)
            {
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "Order not found"
                });
            }

            _logger.LogInformation("Order tracking added: {OrderId} by user: {UserId}", id, userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Order tracking added successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while adding order tracking for {OrderId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while adding order tracking"
            });
        }
    }

    /// <summary>
    /// Process order payment (Admin/Manager only)
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="processPaymentDto">Payment processing data</param>
    /// <returns>Success message</returns>
    [HttpPost("{id:int}/process-payment")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    [ProducesResponseType(typeof(ApiResponseDto), 404)]
    public async Task<ActionResult<ApiResponseDto>> ProcessOrderPayment(int id, [FromBody] ProcessPaymentDto processPaymentDto)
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

            var success = await _orderService.ProcessOrderPaymentAsync(id, processPaymentDto, userId.Value);

            if (!success)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Payment processing failed or order not found"
                });
            }

            _logger.LogInformation("Order payment processed: {OrderId} by user: {UserId}", id, userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Payment processed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while processing payment for order {OrderId}", id);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while processing payment"
            });
        }
    }

    /// <summary>
    /// Get order statistics (Admin/Manager only)
    /// </summary>
    /// <param name="fromDate">Statistics from date</param>
    /// <param name="toDate">Statistics to date</param>
    /// <returns>Order statistics</returns>
    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponseDto<OrderStatisticsDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 403)]
    public async Task<ActionResult<ApiResponseDto<OrderStatisticsDto>>> GetOrderStatistics(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        try
        {
            var stats = await _orderService.GetOrderStatisticsAsync(fromDate, toDate);

            return Ok(new ApiResponseDto<OrderStatisticsDto>
            {
                Success = true,
                Message = "Order statistics retrieved successfully",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving order statistics");
            
            return StatusCode(500, new ApiResponseDto<OrderStatisticsDto>
            {
                Success = false,
                Message = "An error occurred while retrieving order statistics"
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

    private string? GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value;
    }

    #endregion
}