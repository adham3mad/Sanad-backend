using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class TokenRepository : GenericRepository<Token, Guid>, ITokenRepository
{
    public TokenRepository(DbEntity context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Token>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await DbSet.Where(t => t.UserId == userId).ToListAsync(ct);

    public async Task<IReadOnlyList<Token>> GetByUserIdAndValueAsync(
        Guid userId,
        string tokenValue,
        CancellationToken ct = default) =>
        await DbSet.Where(t => t.UserId == userId && t.TokenValue == tokenValue).ToListAsync(ct);

    public async Task<Token?> GetValidTokenAsync(
        Guid userId,
        string tokenType,
        string tokenValue,
        CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(
            t => t.UserId == userId &&
                 t.TokenType == tokenType &&
                 t.TokenValue == tokenValue &&
                 !t.IsRevoked,
            ct);

    public async Task<IReadOnlyList<Token>> GetExpiredTokensAsync(DateTime utcNow, CancellationToken ct = default) =>
        await DbSet.Where(t => t.ExpiryDate < utcNow).ToListAsync(ct);
}
