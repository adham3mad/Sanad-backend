using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface ITokenRepository : IRepository<Token, Guid>
{
    Task<IReadOnlyList<Token>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<Token>> GetByUserIdAndValueAsync(Guid userId, string tokenValue, CancellationToken ct = default);
    Task<Token?> GetValidTokenAsync(Guid userId, string tokenType, string tokenValue, CancellationToken ct = default);
    Task<IReadOnlyList<Token>> GetExpiredTokensAsync(DateTime utcNow, CancellationToken ct = default);
}
