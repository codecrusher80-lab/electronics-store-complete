using ElectronicsStore.API.DTOs;
using ElectronicsStore.API.Models;

namespace ElectronicsStore.API.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(int userId);
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    Task<bool> ConfirmEmailAsync(string userId, string code);
    Task<bool> ResendEmailConfirmationAsync(string email);
    Task<ApplicationUser?> GetCurrentUserAsync(int userId);
    Task<bool> EnableTwoFactorAsync(int userId);
    Task<bool> DisableTwoFactorAsync(int userId);
    Task<string> GenerateJwtTokenAsync(ApplicationUser user);
    Task<bool> ValidateTokenAsync(string token);
}

public interface IUserService
{
    Task<PagedResultDto<UserDto>> GetUsersAsync(UserSearchDto searchDto);
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<UserDto> UpdateUserAsync(int userId, UpdateUserDto updateUserDto);
    Task<bool> DeleteUserAsync(int userId);
    Task<bool> ToggleUserStatusAsync(int userId);
    Task<UserProfileDto?> GetUserProfileAsync(int userId);
    Task<UserProfileDto> UpdateUserProfileAsync(int userId, UpdateUserProfileDto updateDto);
    Task<List<AddressDto>> GetUserAddressesAsync(int userId);
    Task<AddressDto> CreateAddressAsync(int userId, CreateAddressDto createAddressDto);
    Task<AddressDto> UpdateAddressAsync(int userId, int addressId, UpdateAddressDto updateAddressDto);
    Task<bool> DeleteAddressAsync(int userId, int addressId);
    Task<bool> SetDefaultAddressAsync(int userId, int addressId);
}

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetProductsAsync(ProductSearchDto searchDto);
    Task<ProductDetailDto?> GetProductByIdAsync(int productId);
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<ProductDto> UpdateProductAsync(int productId, UpdateProductDto updateProductDto);
    Task<bool> DeleteProductAsync(int productId);
    Task<bool> ToggleProductStatusAsync(int productId);
    Task<List<ProductDto>> GetFeaturedProductsAsync(int count = 10);
    Task<List<ProductDto>> GetRelatedProductsAsync(int productId, int count = 5);
    Task<List<ProductDto>> GetProductsByCategoryAsync(int categoryId, int page = 1, int pageSize = 20);
    Task<List<ProductDto>> GetProductsByBrandAsync(int brandId, int page = 1, int pageSize = 20);
    Task<bool> UpdateStockAsync(int productId, int quantity);
    Task<List<ProductDto>> GetLowStockProductsAsync();
    Task<ProductStatsDto> GetProductStatsAsync();
}

public interface IOrderService
{
    Task<PagedResultDto<OrderDto>> GetOrdersAsync(OrderSearchDto searchDto);
    Task<OrderDetailDto?> GetOrderByIdAsync(int orderId);
    Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto createOrderDto);
    Task<OrderDto> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto updateStatusDto);
    Task<bool> CancelOrderAsync(int orderId, string reason);
    Task<List<OrderDto>> GetUserOrdersAsync(int userId, int page = 1, int pageSize = 10);
    Task<OrderStatsDto> GetOrderStatsAsync();
    Task<List<OrderDto>> GetRecentOrdersAsync(int count = 10);
    Task<bool> UpdateTrackingInfoAsync(int orderId, UpdateTrackingDto updateTrackingDto);
    Task<decimal> CalculateOrderTotalAsync(List<OrderItemDto> items, int? shippingAddressId = null);
}

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int categoryId);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<CategoryDto> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto);
    Task<bool> DeleteCategoryAsync(int categoryId);
    Task<List<CategoryDto>> GetCategoryHierarchyAsync();
    Task<List<CategoryDto>> GetActiveCategoriesAsync();
}

public interface IBrandService
{
    Task<List<BrandDto>> GetBrandsAsync();
    Task<BrandDto?> GetBrandByIdAsync(int brandId);
    Task<BrandDto> CreateBrandAsync(CreateBrandDto createBrandDto);
    Task<BrandDto> UpdateBrandAsync(int brandId, UpdateBrandDto updateBrandDto);
    Task<bool> DeleteBrandAsync(int brandId);
    Task<List<BrandDto>> GetActiveBrandsAsync();
}

public interface IReviewService
{
    Task<PagedResultDto<ReviewDto>> GetProductReviewsAsync(int productId, int page = 1, int pageSize = 10);
    Task<ReviewDto> CreateReviewAsync(int userId, CreateReviewDto createReviewDto);
    Task<ReviewDto> UpdateReviewAsync(int userId, int reviewId, UpdateReviewDto updateReviewDto);
    Task<bool> DeleteReviewAsync(int userId, int reviewId);
    Task<bool> ToggleReviewHelpfulAsync(int userId, int reviewId);
    Task<ReviewSummaryDto> GetReviewSummaryAsync(int productId);
    Task<List<ReviewDto>> GetUserReviewsAsync(int userId, int page = 1, int pageSize = 10);
}

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId);
    Task<CartDto> AddToCartAsync(int userId, AddToCartDto addToCartDto);
    Task<CartDto> UpdateCartItemAsync(int userId, int productId, int quantity);
    Task<CartDto> RemoveFromCartAsync(int userId, int productId);
    Task<bool> ClearCartAsync(int userId);
    Task<int> GetCartItemCountAsync(int userId);
}

public interface IPaymentService
{
    Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto paymentRequestDto);
    Task<PaymentResponseDto> VerifyPaymentAsync(VerifyPaymentDto verifyPaymentDto);
    Task<PaymentResponseDto> RefundPaymentAsync(RefundPaymentDto refundPaymentDto);
    Task<List<PaymentMethodDto>> GetAvailablePaymentMethodsAsync();
}

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string email, string fullName);
    Task SendOrderConfirmationEmailAsync(string email, OrderDetailDto order);
    Task SendPasswordResetEmailAsync(string email, string resetToken);
    Task SendEmailVerificationAsync(string email, string verificationToken);
    Task SendOrderStatusUpdateEmailAsync(string email, OrderDetailDto order, string newStatus);
}

public interface IFileService
{
    Task<string> UploadFileAsync(IFormFile file, string folder);
    Task<bool> DeleteFileAsync(string filePath);
    Task<List<string>> GetAllowedFileExtensions();
    Task<long> GetMaxFileSize();
}