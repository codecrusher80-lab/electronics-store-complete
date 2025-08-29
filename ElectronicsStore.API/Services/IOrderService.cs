using ElectronicsStore.API.DTOs;

namespace ElectronicsStore.API.Services;

/// <summary>
/// Order service interface for managing orders in the electronics store
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Get user's orders with pagination and filtering
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="status">Order status filter</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Paginated user orders</returns>
    Task<PaginatedResultDto<OrderDto>> GetUserOrdersAsync(int userId, string? status = null, int page = 1, int pageSize = 20);

    /// <summary>
    /// Get all orders with advanced filtering (Admin/Manager only)
    /// </summary>
    /// <param name="filter">Order filter criteria</param>
    /// <returns>Paginated order results</returns>
    Task<PaginatedResultDto<OrderDto>> GetAllOrdersAsync(OrderFilterDto filter);

    /// <summary>
    /// Get order by ID with access control
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="userId">Current user ID</param>
    /// <param name="userRole">Current user role</param>
    /// <returns>Order details or null if not found/accessible</returns>
    Task<OrderDetailsDto?> GetOrderByIdAsync(int orderId, int userId, string? userRole);

    /// <summary>
    /// Create a new order from cart or direct items
    /// </summary>
    /// <param name="createOrderDto">Order creation data</param>
    /// <param name="userId">User creating the order</param>
    /// <returns>Created order or null if failed</returns>
    Task<OrderDto?> CreateOrderAsync(CreateOrderDto createOrderDto, int userId);

    /// <summary>
    /// Update order status with validation and notifications
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="status">New status</param>
    /// <param name="notes">Optional status change notes</param>
    /// <param name="updatedById">ID of user making the change</param>
    /// <returns>True if updated successfully</returns>
    Task<bool> UpdateOrderStatusAsync(int orderId, string status, string? notes, int updatedById);

    /// <summary>
    /// Cancel an order with validation and refund processing
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="reason">Cancellation reason</param>
    /// <param name="userId">User cancelling the order</param>
    /// <param name="userRole">User role for permission checking</param>
    /// <returns>True if cancelled successfully</returns>
    Task<bool> CancelOrderAsync(int orderId, string reason, int userId, string? userRole);

    /// <summary>
    /// Get order tracking information
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="userId">Current user ID</param>
    /// <param name="userRole">Current user role</param>
    /// <returns>Order tracking details or null if not found/accessible</returns>
    Task<OrderTrackingDto?> GetOrderTrackingAsync(int orderId, int userId, string? userRole);

    /// <summary>
    /// Add tracking information to an order
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="trackingDto">Tracking information</param>
    /// <param name="addedById">ID of user adding tracking</param>
    /// <returns>True if added successfully</returns>
    Task<bool> AddOrderTrackingAsync(int orderId, AddOrderTrackingDto trackingDto, int addedById);

    /// <summary>
    /// Process order payment
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="paymentDto">Payment processing data</param>
    /// <param name="processedById">ID of user processing payment</param>
    /// <returns>True if processed successfully</returns>
    Task<bool> ProcessOrderPaymentAsync(int orderId, ProcessPaymentDto paymentDto, int processedById);

    /// <summary>
    /// Calculate order totals including taxes, shipping, and discounts
    /// </summary>
    /// <param name="items">Order items</param>
    /// <param name="shippingAddressId">Shipping address ID for tax calculation</param>
    /// <param name="couponCode">Optional coupon code</param>
    /// <returns>Order calculation result</returns>
    Task<OrderCalculationDto> CalculateOrderTotalsAsync(List<OrderItemDto> items, int? shippingAddressId, string? couponCode);

    /// <summary>
    /// Get order statistics for dashboard
    /// </summary>
    /// <param name="fromDate">Optional start date filter</param>
    /// <param name="toDate">Optional end date filter</param>
    /// <returns>Order statistics</returns>
    Task<OrderStatisticsDto> GetOrderStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);

    /// <summary>
    /// Get recent orders for dashboard
    /// </summary>
    /// <param name="count">Number of orders to return</param>
    /// <returns>Recent orders</returns>
    Task<List<OrderDto>> GetRecentOrdersAsync(int count = 10);

    /// <summary>
    /// Get orders by date range
    /// </summary>
    /// <param name="fromDate">Start date</param>
    /// <param name="toDate">End date</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Orders in date range</returns>
    Task<PaginatedResultDto<OrderDto>> GetOrdersByDateRangeAsync(DateTime fromDate, DateTime toDate, int page = 1, int pageSize = 20);

    /// <summary>
    /// Get orders requiring attention (pending, delayed, etc.)
    /// </summary>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Orders requiring attention</returns>
    Task<PaginatedResultDto<OrderDto>> GetOrdersRequiringAttentionAsync(int page = 1, int pageSize = 20);

    /// <summary>
    /// Generate order invoice
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="userId">Current user ID</param>
    /// <param name="userRole">Current user role</param>
    /// <returns>Invoice data or null if not accessible</returns>
    Task<OrderInvoiceDto?> GenerateOrderInvoiceAsync(int orderId, int userId, string? userRole);

    /// <summary>
    /// Validate order items availability and pricing
    /// </summary>
    /// <param name="items">Order items to validate</param>
    /// <returns>Validation result with any issues</returns>
    Task<OrderValidationDto> ValidateOrderItemsAsync(List<CreateOrderItemDto> items);

    /// <summary>
    /// Update order shipping address
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="shippingAddress">New shipping address</param>
    /// <param name="userId">User making the change</param>
    /// <param name="userRole">User role for permission checking</param>
    /// <returns>True if updated successfully</returns>
    Task<bool> UpdateOrderShippingAddressAsync(int orderId, AddressDto shippingAddress, int userId, string? userRole);

    /// <summary>
    /// Process order refund
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="refundDto">Refund processing data</param>
    /// <param name="processedById">ID of user processing refund</param>
    /// <returns>True if processed successfully</returns>
    Task<bool> ProcessOrderRefundAsync(int orderId, ProcessRefundDto refundDto, int processedById);

    /// <summary>
    /// Get order export data for reporting
    /// </summary>
    /// <param name="fromDate">Start date</param>
    /// <param name="toDate">End date</param>
    /// <param name="format">Export format (CSV, Excel, etc.)</param>
    /// <returns>Export data</returns>
    Task<OrderExportDto> ExportOrdersAsync(DateTime fromDate, DateTime toDate, string format = "CSV");
}