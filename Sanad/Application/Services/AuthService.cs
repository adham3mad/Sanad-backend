using Microsoft.Extensions.Options;
using Sanad.Application.Common;
using Sanad.Application.Common.Settings;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Constants;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ITokenRepository _tokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IEmailSender _emailSender;
    private readonly IEmailTemplateBuilder _emailTemplateBuilder;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        ITokenRepository tokenRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IEmailSender emailSender,
        IEmailTemplateBuilder emailTemplateBuilder,
        IDateTimeProvider dateTimeProvider,
        IOptions<JwtSettings> jwtOptions)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _tokenRepository = tokenRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _emailSender = emailSender;
        _emailTemplateBuilder = emailTemplateBuilder;
        _dateTimeProvider = dateTimeProvider;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<Result> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        if (await _userRepository.ExistsByEmailAsync(dto.Email, ct))
            return Result.Failure("Email already registered", ErrorType.Conflict);

        var defaultRole = await _roleRepository.GetByNameAsync(RoleNames.DefaultUser, ct);
        if (defaultRole is null)
            return Result.Failure("Default user role not found", ErrorType.Validation);

        var user = new User(
            name: dto.Name,
            email: dto.Email,
            passwordHash: _passwordHasher.Hash(dto.Password),
            roleId: defaultRole.Id,
            phone: dto.Phone,
            address: dto.Address,
            image: dto.Image,
            isEmailConfirmed: false);

        await _userRepository.AddAsync(user, ct);

        var verificationToken = _tokenService.GenerateSecureToken();
        var utcNow = _dateTimeProvider.UtcNow;
        var tokenEntity = Token.Create(
            user.Id,
            verificationToken,
            TokenTypes.EmailVerification,
            utcNow.AddHours(24),
            utcNow);

        await _tokenRepository.AddAsync(tokenEntity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var emailContent = _emailTemplateBuilder.BuildVerificationEmail(user.Id, verificationToken);
        await _emailSender.SendEmailAsync(
            user.Email,
            emailContent.Subject,
            emailContent.Html,
            emailContent.PlainText,
            user.Name,
            ct);

        return Result.Success("Registration successful. Verification email sent.");
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(LogInDto dto, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByEmailWithRoleAsync(dto.Email, ct);
        if (user is null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
            return Result<LoginResponseDto>.Failure("Invalid email or password", ErrorType.Unauthorized);

        if (!user.IsEmailConfirmed)
            return Result<LoginResponseDto>.Failure("Please verify your email first.", ErrorType.Unauthorized);

        var utcNow = _dateTimeProvider.UtcNow;
        var lifetimeDays = dto.RememberMe
            ? _jwtSettings.RememberMeLifetimeDays
            : _jwtSettings.DefaultLifetimeDays;
        var expiresAt = utcNow.AddDays(lifetimeDays);

        var jwtToken = _tokenService.GenerateJwtToken(user, expiresAt);

        var oldTokens = await _tokenRepository.GetByUserIdAsync(user.Id, ct);
        if (oldTokens.Count > 0)
            _tokenRepository.RemoveRange(oldTokens);

        var tokenEntity = Token.Create(
            user.Id,
            jwtToken,
            TokenTypes.Access,
            expiresAt,
            utcNow);

        await _tokenRepository.AddAsync(tokenEntity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<LoginResponseDto>.Success(
            new LoginResponseDto { Token = jwtToken, ExpiresAt = expiresAt },
            "Login successful");
    }

    public async Task<Result> LogoutAsync(Guid userId, LogoutDto dto, CancellationToken ct = default)
    {
        var tokensToDelete = await _tokenRepository.GetByUserIdAndValueAsync(userId, dto.AccessToken, ct);
        if (tokensToDelete.Count == 0)
            return Result.Failure("Token not found or already removed.", ErrorType.NotFound);

        _tokenRepository.RemoveRange(tokensToDelete);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Logged out successfully from this device.");
    }

    public async Task<Result> VerifyEmailAsync(Guid userId, string token, CancellationToken ct = default)
    {
        var normalizedToken = Uri.UnescapeDataString(token ?? string.Empty);

        var storedToken = await _tokenRepository.GetValidTokenAsync(
            userId,
            TokenTypes.EmailVerification,
            normalizedToken,
            ct);

        if (storedToken is null || !storedToken.IsValid(_dateTimeProvider.UtcNow))
            return Result.Failure("Invalid or expired verification token", ErrorType.Validation);

        var user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is null)
            return Result.Failure("User not found", ErrorType.NotFound);

        user.VerifyEmail();
        _tokenRepository.Remove(storedToken);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Email verified successfully");
    }

    public async Task<Result> ForgotPasswordAsync(ForgetPasswordDto dto, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email, ct);
        if (user is null)
            return Result.Failure("No account found with this email", ErrorType.NotFound);

        var resetToken = _tokenService.GenerateSecureToken();
        var utcNow = _dateTimeProvider.UtcNow;

        var tokenEntity = Token.Create(
            user.Id,
            resetToken,
            TokenTypes.PasswordReset,
            utcNow.AddMinutes(30),
            utcNow);

        await _tokenRepository.AddAsync(tokenEntity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var emailContent = _emailTemplateBuilder.BuildPasswordResetEmail(user.Id, resetToken);
        await _emailSender.SendEmailAsync(
            user.Email,
            emailContent.Subject,
            emailContent.Html,
            emailContent.PlainText,
            user.Name,
            ct);

        return Result.Success("Password reset email sent");
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default)
    {
        var storedToken = await _tokenRepository.GetValidTokenAsync(
            dto.UserId,
            TokenTypes.PasswordReset,
            dto.Token,
            ct);

        if (storedToken is null || !storedToken.IsValid(_dateTimeProvider.UtcNow))
            return Result.Failure("Invalid or expired token", ErrorType.Validation);

        var user = await _userRepository.GetByIdAsync(dto.UserId, ct);
        if (user is null)
            return Result.Failure("User not found", ErrorType.NotFound);

        user.ChangePassword(_passwordHasher.Hash(dto.NewPassword));
        storedToken.Revoke();

        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Password reset successful");
    }
}
