using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class MessageRepository : GenericRepository<Message, Guid>, IMessageRepository
{
    public MessageRepository(DbEntity context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Message>> GetByConversationIdAsync(
        int conversationId,
        CancellationToken ct = default) =>
        await DbSet
            .Where(m => m.ConversationId == conversationId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);
}
