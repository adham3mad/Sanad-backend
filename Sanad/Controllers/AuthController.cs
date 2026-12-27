using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Interfaces.Services;

namespace Sanad.Controllers;

[Route("api/[controller]")]
public sealed class AuthController : BaseApiController
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;

    public AuthController(IAuthService authService, ICurrentUserService currentUserService)
    {
        _authService = authService;
        _currentUserService = currentUserService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct) =>
        FromResult(await _authService.RegisterAsync(dto, ct));

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LogInDto dto, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return Ok(new
        {
            success = true,
            token = result.Data!.Token,
            expiresAt = result.Data.ExpiresAt,
            message = result.Message
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] LogoutDto dto, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "User not authenticated." });

        return FromResult(await _authService.LogoutAsync(userId.Value, dto, ct));
    }

    [HttpGet("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromQuery] Guid userId, [FromQuery] string token, CancellationToken ct) =>
        FromResult(await _authService.VerifyEmailAsync(userId, token, ct));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordDto dto, CancellationToken ct) =>
        FromResult(await _authService.ForgotPasswordAsync(dto, ct));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto, CancellationToken ct) =>
        FromResult(await _authService.ResetPasswordAsync(dto, ct));
}
