using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicsStore.API.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    public int UserId { get; set; }

    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingCost { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    [MaxLength(100)]
    public string? PaymentTransactionId { get; set; }

    // Shipping Address
    [Required]
    [MaxLength(200)]
    public string ShippingFirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ShippingLastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ShippingAddressLine1 { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ShippingAddressLine2 { get; set; }

    [Required]
    [MaxLength(100)]
    public string ShippingCity { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ShippingState { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string ShippingPinCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string ShippingCountry { get; set; } = "India";

    // Billing Address (if different from shipping)
    public bool BillingAddressSameAsShipping { get; set; } = true;

    [MaxLength(200)]
    public string? BillingFirstName { get; set; }

    [MaxLength(200)]
    public string? BillingLastName { get; set; }

    [MaxLength(15)]
    public string? BillingPhone { get; set; }

    [MaxLength(200)]
    public string? BillingAddressLine1 { get; set; }

    [MaxLength(200)]
    public string? BillingAddressLine2 { get; set; }

    [MaxLength(100)]
    public string? BillingCity { get; set; }

    [MaxLength(100)]
    public string? BillingState { get; set; }

    [MaxLength(10)]
    public string? BillingPinCode { get; set; }

    [MaxLength(50)]
    public string? BillingCountry { get; set; }

    // Tracking information
    [MaxLength(100)]
    public string? TrackingNumber { get; set; }

    [MaxLength(100)]
    public string? CarrierName { get; set; }

    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    // Notes and special instructions
    [MaxLength(1000)]
    public string? CustomerNotes { get; set; }

    [MaxLength(1000)]
    public string? AdminNotes { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
}

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    // Product snapshot at time of order
    [Required]
    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ProductSKU { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ProductImageUrl { get; set; }

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}

public class OrderStatusHistory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    public OrderStatus Status { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public int ChangedByUserId { get; set; }

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
    public virtual ApplicationUser ChangedByUser { get; set; } = null!;
}

public enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Processing = 3,
    Shipped = 4,
    Delivered = 5,
    Cancelled = 6,
    Returned = 7,
    Refunded = 8
}

public enum PaymentMethod
{
    CashOnDelivery = 1,
    Razorpay = 2,
    PayPal = 3,
    BankTransfer = 4,
    Wallet = 5
}

public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4,
    PartiallyRefunded = 5,
    Cancelled = 6
}