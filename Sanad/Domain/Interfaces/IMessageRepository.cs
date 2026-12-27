using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IMessageRepository : IRepository<Message, Guid>
{
    Task<IReadOnlyList<Message>> GetByConversationIdAsync(int conversationId, CancellationToken ct = default);
}
