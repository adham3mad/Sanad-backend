using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IConversationService
{
    Task<Result<ConversationDto>> CreateAsync(Guid currentUserId, CreateConversationDto dto, CancellationToken ct = default);
    Task<Result<ConversationDto>> GetByIdAsync(int id, Guid currentUserId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ConversationDto>>> GetUserConversationsAsync(Guid targetUserId, Guid currentUserId, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, Guid currentUserId, CancellationToken ct = default);
}
