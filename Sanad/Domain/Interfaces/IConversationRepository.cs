using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IConversationRepository : IRepository<Conversation, int>
{
    Task<Conversation?> GetByIdWithMessagesAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Conversation>> GetByUserIdWithMessagesAsync(Guid userId, CancellationToken ct = default);
}
