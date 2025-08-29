using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ElectronicsStore.API.DTOs;
using ElectronicsStore.API.Services;
using System.Security.Claims;

namespace ElectronicsStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("Auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Login user with email and password
    /// </summary>
    /// <param name="loginDto">Login credentials</param>
    /// <returns>JWT token and user information</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponseDto<AuthResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto<AuthResponseDto>>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            var result = await _authService.LoginAsync(loginDto);

            if (!result.Success)
            {
                _logger.LogWarning("Login failed for email: {Email}", loginDto.Email);
                
                return Unauthorized(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = result.Message,
                    Errors = result.Errors
                });
            }

            _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);

            return Ok(new ApiResponseDto<AuthResponseDto>
            {
                Success = true,
                Message = "Login successful",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during login for email: {Email}", loginDto.Email);
            
            return StatusCode(500, new ApiResponseDto<AuthResponseDto>
            {
                Success = false,
                Message = "An error occurred during login. Please try again."
            });
        }
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    /// <param name="registerDto">User registration information</param>
    /// <returns>JWT token and user information</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponseDto<AuthResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto<AuthResponseDto>>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                });
            }

            if (!registerDto.AcceptTerms)
            {
                return BadRequest(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = "You must accept the terms and conditions to register"
                });
            }

            var result = await _authService.RegisterAsync(registerDto);

            if (!result.Success)
            {
                _logger.LogWarning("Registration failed for email: {Email}", registerDto.Email);
                
                return BadRequest(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = result.Message,
                    Errors = result.Errors
                });
            }

            _logger.LogInformation("User registered successfully: {Email}", registerDto.Email);

            return Ok(new ApiResponseDto<AuthResponseDto>
            {
                Success = true,
                Message = "Registration successful",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during registration for email: {Email}", registerDto.Email);
            
            return StatusCode(500, new ApiResponseDto<AuthResponseDto>
            {
                Success = false,
                Message = "An error occurred during registration. Please try again."
            });
        }
    }

    /// <summary>
    /// Refresh JWT token
    /// </summary>
    /// <param name="refreshTokenDto">Refresh token</param>
    /// <returns>New JWT token</returns>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponseDto<AuthResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto<AuthResponseDto>>> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = "Invalid refresh token"
                });
            }

            var result = await _authService.RefreshTokenAsync(refreshTokenDto.RefreshToken);

            if (!result.Success)
            {
                return Unauthorized(new ApiResponseDto<AuthResponseDto>
                {
                    Success = false,
                    Message = result.Message,
                    Errors = result.Errors
                });
            }

            return Ok(new ApiResponseDto<AuthResponseDto>
            {
                Success = true,
                Message = "Token refreshed successfully",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during token refresh");
            
            return StatusCode(500, new ApiResponseDto<AuthResponseDto>
            {
                Success = false,
                Message = "An error occurred during token refresh. Please try again."
            });
        }
    }

    /// <summary>
    /// Logout user
    /// </summary>
    /// <returns>Success message</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    public async Task<ActionResult<ApiResponseDto>> Logout()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            await _authService.LogoutAsync(userId.Value);

            _logger.LogInformation("User logged out successfully: {UserId}", userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Logged out successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during logout");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred during logout"
            });
        }
    }

    /// <summary>
    /// Forgot password - send reset email
    /// </summary>
    /// <param name="forgotPasswordDto">Email address</param>
    /// <returns>Success message</returns>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto>> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid email address"
                });
            }

            var result = await _authService.ForgotPasswordAsync(forgotPasswordDto.Email);

            if (!result)
            {
                // For security reasons, always return success even if email doesn't exist
                _logger.LogWarning("Password reset requested for non-existent email: {Email}", forgotPasswordDto.Email);
            }
            else
            {
                _logger.LogInformation("Password reset email sent to: {Email}", forgotPasswordDto.Email);
            }

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "If an account with that email exists, a password reset link has been sent."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during forgot password for email: {Email}", forgotPasswordDto.Email);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred. Please try again."
            });
        }
    }

    /// <summary>
    /// Reset password with token
    /// </summary>
    /// <param name="resetPasswordDto">Reset password information</param>
    /// <returns>Success message</returns>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto>> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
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

            var result = await _authService.ResetPasswordAsync(resetPasswordDto);

            if (!result)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid or expired reset token"
                });
            }

            _logger.LogInformation("Password reset successfully for email: {Email}", resetPasswordDto.Email);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Password reset successful. You can now log in with your new password."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during password reset for email: {Email}", resetPasswordDto.Email);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred during password reset. Please try again."
            });
        }
    }

    /// <summary>
    /// Change password for authenticated user
    /// </summary>
    /// <param name="changePasswordDto">Password change information</param>
    /// <returns>Success message</returns>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto>> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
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
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            var result = await _authService.ChangePasswordAsync(userId.Value, changePasswordDto);

            if (!result)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Current password is incorrect"
                });
            }

            _logger.LogInformation("Password changed successfully for user: {UserId}", userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Password changed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during password change");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred during password change. Please try again."
            });
        }
    }

    /// <summary>
    /// Get current authenticated user information
    /// </summary>
    /// <returns>User information</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponseDto<UserDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> GetMe()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(new ApiResponseDto<UserDto>
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            var user = await _authService.GetCurrentUserAsync(userId.Value);

            if (user == null)
            {
                return Unauthorized(new ApiResponseDto<UserDto>
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            return Ok(new ApiResponseDto<UserDto>
            {
                Success = true,
                Message = "User information retrieved successfully",
                Data = new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = user.FullName,
                    Email = user.Email!,
                    Phone = user.PhoneNumber,
                    DateOfBirth = user.DateOfBirth,
                    Gender = user.Gender,
                    IsActive = user.IsActive,
                    EmailVerified = user.EmailVerified,
                    PhoneVerified = user.PhoneVerified,
                    ProfilePicture = user.ProfilePicture,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting user information");
            
            return StatusCode(500, new ApiResponseDto<UserDto>
            {
                Success = false,
                Message = "An error occurred while retrieving user information"
            });
        }
    }

    /// <summary>
    /// Confirm email address
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="code">Confirmation code</param>
    /// <returns>Success message</returns>
    [HttpGet("confirm-email")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto>> ConfirmEmail(string userId, string code)
    {
        try
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(code))
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid confirmation link"
                });
            }

            var result = await _authService.ConfirmEmailAsync(userId, code);

            if (!result)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid or expired confirmation code"
                });
            }

            _logger.LogInformation("Email confirmed successfully for user: {UserId}", userId);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Email confirmed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during email confirmation");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred during email confirmation"
            });
        }
    }

    /// <summary>
    /// Resend email confirmation
    /// </summary>
    /// <param name="forgotPasswordDto">Email address</param>
    /// <returns>Success message</returns>
    [HttpPost("resend-email-confirmation")]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 400)]
    public async Task<ActionResult<ApiResponseDto>> ResendEmailConfirmation([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid email address"
                });
            }

            var result = await _authService.ResendEmailConfirmationAsync(forgotPasswordDto.Email);

            if (!result)
            {
                // For security reasons, always return success even if email doesn't exist
                _logger.LogWarning("Email confirmation requested for non-existent email: {Email}", forgotPasswordDto.Email);
            }
            else
            {
                _logger.LogInformation("Email confirmation resent to: {Email}", forgotPasswordDto.Email);
            }

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "If an account with that email exists, a confirmation email has been sent."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during resend email confirmation for: {Email}", forgotPasswordDto.Email);
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred. Please try again."
            });
        }
    }

    /// <summary>
    /// Enable two-factor authentication
    /// </summary>
    /// <returns>Success message</returns>
    [HttpPost("enable-2fa")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto>> EnableTwoFactor()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            var result = await _authService.EnableTwoFactorAsync(userId.Value);

            if (!result)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Failed to enable two-factor authentication"
                });
            }

            _logger.LogInformation("Two-factor authentication enabled for user: {UserId}", userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Two-factor authentication enabled successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while enabling two-factor authentication");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while enabling two-factor authentication"
            });
        }
    }

    /// <summary>
    /// Disable two-factor authentication
    /// </summary>
    /// <returns>Success message</returns>
    [HttpPost("disable-2fa")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto>> DisableTwoFactor()
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            var result = await _authService.DisableTwoFactorAsync(userId.Value);

            if (!result)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Failed to disable two-factor authentication"
                });
            }

            _logger.LogInformation("Two-factor authentication disabled for user: {UserId}", userId.Value);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Two-factor authentication disabled successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while disabling two-factor authentication");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred while disabling two-factor authentication"
            });
        }
    }

    /// <summary>
    /// Validate JWT token
    /// </summary>
    /// <returns>Token validation result</returns>
    [HttpPost("validate-token")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponseDto), 200)]
    [ProducesResponseType(typeof(ApiResponseDto), 401)]
    public async Task<ActionResult<ApiResponseDto>> ValidateToken()
    {
        try
        {
            var token = Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
            
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "No token provided"
                });
            }

            var isValid = await _authService.ValidateTokenAsync(token);

            if (!isValid)
            {
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid token"
                });
            }

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Token is valid"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during token validation");
            
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "An error occurred during token validation"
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

    private string? GetCurrentUserEmail()
    {
        return User.FindFirst(ClaimTypes.Email)?.Value;
    }

    private string? GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value;
    }

    #endregion
}