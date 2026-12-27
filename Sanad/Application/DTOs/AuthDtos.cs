using Sanad.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class LogInDto
{
    [Required(ErrorMessage = "Email address is required.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public sealed class RegisterDto
{
    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must contain at least 6 characters.")]
    [StrongPassword]
    public string Password { get; set; } = string.Empty;

    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Image { get; set; }
}

public sealed class ForgetPasswordDto
{
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public sealed class ResetPasswordDto
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;

    [Required]
    [StrongPassword]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class LogoutDto
{
    [Required]
    public string AccessToken { get; set; } = string.Empty;
}

public sealed class VerifyEmailDto
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
}

public sealed class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
