using Microsoft.Extensions.Options;
using Sanad.Application.Common.Settings;
using Sanad.Attributes;
using Sanad.Infrastructure.Security;
using Sanad.Models.Data;
using Sanad.Tests.Fakes;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace Sanad.Tests.Security;

public class SecurityComponentsTests
{
    [Fact]
    public void BcryptPasswordHasher_HashesAndVerifiesPasswords()
    {
        var hasher = new BcryptPasswordHasher();
        var hash = hasher.Hash("Secret@123");

        Assert.NotEqual("Secret@123", hash);
        Assert.True(hasher.Verify("Secret@123", hash));
        Assert.False(hasher.Verify("Wrong@123", hash));
    }

    [Fact]
    public void JwtTokenService_GeneratesValidJwtWithExpectedClaimsAndKey()
    {
        var clock = new FakeDateTimeProvider();
        var options = Options.Create(new JwtSettings
        {
            Key = "SuperSecretTestSigningKey_AtLeast32Bytes!",
            Issuer = "Sanad",
            Audience = "SanadClient"
        });
        var service = new JwtTokenService(options, clock);

        var role = new Role("Admin");
        var user = new User("Adham", "adham@example.com", "hash");
        user.AssignRole(role);

        var expiresAt = clock.UtcNow.AddHours(6);
        var jwtString = service.GenerateJwtToken(user, expiresAt);

        var handler = new JwtSecurityTokenHandler();
        var parsed = handler.ReadJwtToken(jwtString);

        Assert.Equal("Sanad", parsed.Issuer);
        Assert.Contains("SanadClient", parsed.Audiences);
        Assert.Equal(user.Id.ToString(), parsed.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal("Admin", parsed.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal(expiresAt, parsed.ValidTo);
    }

    [Theory]
    [InlineData("Strong@1", true)]
    [InlineData("weakpassword1!", false)]
    [InlineData("WEAKPASSWORD1!", false)]
    [InlineData("NoDigitsHere!", false)]
    [InlineData("NoSpecial123", false)]
    public void StrongPasswordAttribute_EnforcesComplexityRules(string password, bool isValid)
    {
        var attribute = new StrongPasswordAttribute();
        var result = attribute.GetValidationResult(password, new ValidationContext(new object()));

        Assert.Equal(isValid, result == ValidationResult.Success);
    }
}
