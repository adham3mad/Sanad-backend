using Microsoft.Extensions.Options;
using Sanad.Application.Common;
using Sanad.Application.Common.Settings;
using Sanad.Application.DTOs;
using Sanad.Application.Services;
using Sanad.Domain.Constants;
using Sanad.Infrastructure.Email;
using Sanad.Models.Data;
using Sanad.Tests.Fakes;
using Xunit;

namespace Sanad.Tests.Services;

public class AuthServiceTests
{
    private readonly FakeUserRepository _userRepo = new();
    private readonly FakeRoleRepository _roleRepo = new();
    private readonly FakeTokenRepository _tokenRepo = new();
    private readonly FakeUnitOfWork _uow = new();
    private readonly FakePasswordHasher _hasher = new();
    private readonly FakeTokenService _tokenService = new();
    private readonly FakeEmailSender _emailSender = new();
    private readonly FakeDateTimeProvider _clock = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _roleRepo.Roles.Add(new Role(RoleNames.DefaultUser));

        var templates = new EmailTemplateBuilder(Options.Create(new FrontendSettings
        {
            BaseUrl = "https://example.com"
        }));

        var jwtOptions = Options.Create(new JwtSettings
        {
            Key = "01234567890123456789012345678901",
            Issuer = "Sanad",
            Audience = "SanadClient",
            DefaultLifetimeDays = 1,
            RememberMeLifetimeDays = 10
        });

        _sut = new AuthService(
            _userRepo,
            _roleRepo,
            _tokenRepo,
            _uow,
            _hasher,
            _tokenService,
            _emailSender,
            templates,
            _clock,
            jwtOptions);
    }

    [Fact]
    public async Task RegisterAsync_CreatesUser_StoresToken_AndSendsVerificationEmail()
    {
        var result = await _sut.RegisterAsync(new RegisterDto
        {
            Name = "Adham",
            Email = "adham@example.com",
            Password = "Strong@Password1"
        });

        Assert.True(result.IsSuccess);
        Assert.Single(_userRepo.Users);
        Assert.Single(_tokenRepo.Tokens);
        Assert.Equal(TokenTypes.EmailVerification, _tokenRepo.Tokens[0].TokenType);
        Assert.Single(_emailSender.SentEmails);
        Assert.Equal("adham@example.com", _emailSender.SentEmails[0].To);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ReturnsConflict()
    {
        _userRepo.Users.Add(new User("Existing", "dup@example.com", "hash"));

        var result = await _sut.RegisterAsync(new RegisterDto
        {
            Name = "New",
            Email = "dup@example.com",
            Password = "Strong@Password1"
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task LoginAsync_UnverifiedEmail_ReturnsUnauthorized()
    {
        var user = new User("Adham", "adham@example.com", _hasher.Hash("Pass@123"), isEmailConfirmed: false);
        _userRepo.Users.Add(user);

        var result = await _sut.LoginAsync(new LogInDto
        {
            Email = "adham@example.com",
            Password = "Pass@123"
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_RespectsRememberMeLifetime()
    {
        var user = new User("Adham", "adham@example.com", _hasher.Hash("Pass@123"), isEmailConfirmed: true);
        _userRepo.Users.Add(user);

        var result = await _sut.LoginAsync(new LogInDto
        {
            Email = "adham@example.com",
            Password = "Pass@123",
            RememberMe = true
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(_clock.UtcNow.AddDays(10), result.Data!.ExpiresAt);
        Assert.Single(_tokenRepo.Tokens);
        Assert.Equal(TokenTypes.Access, _tokenRepo.Tokens[0].TokenType);
    }

    [Fact]
    public async Task VerifyEmail_And_ResetPassword_FlowsWorkEndToEnd()
    {
        var user = new User("Adham", "flow@example.com", _hasher.Hash("Old@Pass1"), isEmailConfirmed: false);
        _userRepo.Users.Add(user);

        var verifyToken = Token.Create(user.Id, "verify+token", TokenTypes.EmailVerification, _clock.UtcNow.AddHours(1), _clock.UtcNow);
        _tokenRepo.Tokens.Add(verifyToken);

        var verifyResult = await _sut.VerifyEmailAsync(user.Id, Uri.EscapeDataString("verify+token"));
        Assert.True(verifyResult.IsSuccess);
        Assert.True(user.IsEmailConfirmed);
        Assert.Empty(_tokenRepo.Tokens);

        var forgotResult = await _sut.ForgotPasswordAsync(new ForgetPasswordDto { Email = "flow@example.com" });
        Assert.True(forgotResult.IsSuccess);
        var resetToken = _tokenRepo.Tokens.Single();

        var resetResult = await _sut.ResetPasswordAsync(new ResetPasswordDto
        {
            UserId = user.Id,
            Token = resetToken.TokenValue,
            NewPassword = "New@Password2"
        });
        Assert.True(resetResult.IsSuccess);
        Assert.True(resetToken.IsRevoked);
        Assert.True(_hasher.Verify("New@Password2", user.PasswordHash));
    }

    [Fact]
    public async Task LogoutAsync_RemovesMatchingToken()
    {
        var userId = Guid.NewGuid();
        _tokenRepo.Tokens.Add(Token.Create(userId, "token-1", TokenTypes.Access, _clock.UtcNow.AddDays(1), _clock.UtcNow));

        var result = await _sut.LogoutAsync(userId, new LogoutDto { AccessToken = "token-1" });
        Assert.True(result.IsSuccess);
        Assert.Empty(_tokenRepo.Tokens);

        var missing = await _sut.LogoutAsync(userId, new LogoutDto { AccessToken = "token-1" });
        Assert.False(missing.IsSuccess);
        Assert.Equal(ErrorType.NotFound, missing.ErrorType);
    }
}
