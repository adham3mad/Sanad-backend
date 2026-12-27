using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IMessageService
{
    Task<Result<MessageDto>> CreateMessageAsync(Guid currentUserId, CreateMessageDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MessageDto>>> GetConversationMessagesAsync(int conversationId, Guid currentUserId, CancellationToken ct = default);
    Task<Result<string>> GetSourceDocsAsync(Guid messageId, Guid currentUserId, CancellationToken ct = default);
    Task<Result> DeleteMessageAsync(Guid messageId, Guid currentUserId, CancellationToken ct = default);
}
