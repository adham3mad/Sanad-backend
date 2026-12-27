using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task<Result<LoginResponseDto>> LoginAsync(LogInDto dto, CancellationToken ct = default);
    Task<Result> LogoutAsync(Guid userId, LogoutDto dto, CancellationToken ct = default);
    Task<Result> VerifyEmailAsync(Guid userId, string token, CancellationToken ct = default);
    Task<Result> ForgotPasswordAsync(ForgetPasswordDto dto, CancellationToken ct = default);
    Task<Result> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default);
}
