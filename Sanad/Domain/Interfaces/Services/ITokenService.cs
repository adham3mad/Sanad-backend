using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces.Services;

public interface ITokenService
{
    string GenerateJwtToken(User user, DateTime expiresAtUtc);
    string GenerateSecureToken();
}
