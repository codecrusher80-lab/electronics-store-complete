using System.ComponentModel.DataAnnotations;
using ElectronicsStore.API.Models;

namespace ElectronicsStore.API.DTOs;

// Address DTOs
public class AddressDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PinCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public AddressType Type { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public string? Label { get; set; }
    public string FormattedAddress { get; set; } = string.Empty;
}

public class CreateAddressDto
{
    [Required(ErrorMessage = "First name is required")]
    [MaxLength(100, ErrorMessage = "First name cannot exceed 100 characters")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [MaxLength(100, ErrorMessage = "Last name cannot exceed 100 characters")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address line 1 is required")]
    [MaxLength(200, ErrorMessage = "Address line 1 cannot exceed 200 characters")]
    public string AddressLine1 { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Address line 2 cannot exceed 200 characters")]
    public string? AddressLine2 { get; set; }

    [Required(ErrorMessage = "City is required")]
    [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    [MaxLength(100, ErrorMessage = "State cannot exceed 100 characters")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pin code is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pin code must be 6 digits")]
    public string PinCode { get; set; } = string.Empty;

    public string Country { get; set; } = "India";

    public AddressType Type { get; set; } = AddressType.Home;

    public bool IsDefault { get; set; } = false;

    [MaxLength(50, ErrorMessage = "Label cannot exceed 50 characters")]
    public string? Label { get; set; }
}

public class UpdateAddressDto : CreateAddressDto
{
}

// Review DTOs
public class ReviewDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserProfilePicture { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    public bool IsApproved { get; set; }
    public int HelpfulCount { get; set; }
    public bool IsHelpfulByCurrentUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ReviewImageDto> Images { get; set; } = new List<ReviewImageDto>();
}

public class CreateReviewDto
{
    [Required(ErrorMessage = "Product ID is required")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Rating is required")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters")]
    public string Comment { get; set; } = string.Empty;

    public List<string> ImageUrls { get; set; } = new List<string>();
}

public class UpdateReviewDto : CreateReviewDto
{
}

public class ReviewImageDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
}

public class ReviewSummaryDto
{
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public RatingDistributionDto RatingDistribution { get; set; } = new RatingDistributionDto();
}

// Cart DTOs
public class CartDto
{
    public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    public int TotalItems { get; set; }
    public decimal SubTotal { get; set; }
    public decimal EstimatedTax { get; set; }
    public decimal EstimatedShipping { get; set; }
    public decimal EstimatedTotal { get; set; }
}

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public string ProductImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public bool IsOnSale { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public int MaxQuantity { get; set; } // Available stock
    public bool IsInStock { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AddToCartDto
{
    [Required(ErrorMessage = "Product ID is required")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
    public int Quantity { get; set; }
}

// Payment DTOs
public class PaymentRequestDto
{
    [Required(ErrorMessage = "Order ID is required")]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Payment method is required")]
    public PaymentMethod PaymentMethod { get; set; }

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, 10000000, ErrorMessage = "Amount must be between ₹0.01 and ₹1,00,00,000")]
    public decimal Amount { get; set; }

    public string? PaymentMethodId { get; set; } // For saved payment methods
    public Dictionary<string, string> PaymentData { get; set; } = new Dictionary<string, string>();
}

public class PaymentResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? ClientSecret { get; set; }
    public PaymentStatus Status { get; set; }
    public decimal Amount { get; set; }
    public Dictionary<string, object> AdditionalData { get; set; } = new Dictionary<string, object>();
}

public class VerifyPaymentDto
{
    [Required(ErrorMessage = "Transaction ID is required")]
    public string TransactionId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Payment method is required")]
    public PaymentMethod PaymentMethod { get; set; }

    public Dictionary<string, string> VerificationData { get; set; } = new Dictionary<string, string>();
}

public class RefundPaymentDto
{
    [Required(ErrorMessage = "Transaction ID is required")]
    public string TransactionId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, 10000000, ErrorMessage = "Refund amount must be between ₹0.01 and ₹1,00,00,000")]
    public decimal Amount { get; set; }

    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string? Reason { get; set; }
}

public class PaymentMethodDto
{
    public PaymentMethod Method { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public Dictionary<string, object> Configuration { get; set; } = new Dictionary<string, object>();
}

// Notification DTOs
public class NotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string? ActionUrl { get; set; }
    public string? ActionText { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

public class CreateNotificationDto
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required")]
    [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; } = NotificationType.General;
    public string? ActionUrl { get; set; }
    public string? ActionText { get; set; }

    // For admin use - send to specific users or all users
    public List<int>? UserIds { get; set; }
    public bool SendToAllUsers { get; set; } = false;
}

// File Upload DTOs
public class FileUploadDto
{
    [Required(ErrorMessage = "File is required")]
    public IFormFile File { get; set; } = null!;

    [Required(ErrorMessage = "Folder is required")]
    public string Folder { get; set; } = string.Empty;
}

public class FileUploadResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
}

// Dashboard DTOs
public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int NewUsersThisMonth { get; set; }
    
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int OrdersThisMonth { get; set; }
    
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    
    public decimal TotalRevenue { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal AverageOrderValue { get; set; }
    
    public List<DailyStatsDto> DailyStats { get; set; } = new List<DailyStatsDto>();
    public List<CategoryStatsDto> CategoryStats { get; set; } = new List<CategoryStatsDto>();
    public List<ProductDto> TopProducts { get; set; } = new List<ProductDto>();
    public List<OrderDto> RecentOrders { get; set; } = new List<OrderDto>();
}

public class DailyStatsDto
{
    public DateTime Date { get; set; }
    public int Orders { get; set; }
    public decimal Revenue { get; set; }
    public int NewUsers { get; set; }
}

// Wishlist DTOs
public class WishlistDto
{
    public List<WishlistItemDto> Items { get; set; } = new List<WishlistItemDto>();
    public int TotalItems { get; set; }
}

public class WishlistItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public bool IsOnSale { get; set; }
    public bool IsInStock { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AddToWishlistDto
{
    [Required(ErrorMessage = "Product ID is required")]
    public int ProductId { get; set; }
}

// Pagination DTO
public class PaginatedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }
    
    public PaginatedResultDto()
    {
    }

    public PaginatedResultDto(List<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        HasPrevious = pageNumber > 1;
        HasNext = pageNumber < TotalPages;
    }
}