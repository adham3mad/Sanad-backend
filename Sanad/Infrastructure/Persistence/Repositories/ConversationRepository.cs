using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class ConversationRepository : GenericRepository<Conversation, int>, IConversationRepository
{
    public ConversationRepository(DbEntity context) : base(context)
    {
    }

    public async Task<Conversation?> GetByIdWithMessagesAsync(int id, CancellationToken ct = default) =>
        await DbSet.Include(c => c.Messages).FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Conversation>> GetByUserIdWithMessagesAsync(
        Guid userId,
        CancellationToken ct = default) =>
        await DbSet
            .Where(c => c.User_Id == userId)
            .Include(c => c.Messages)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);
}
