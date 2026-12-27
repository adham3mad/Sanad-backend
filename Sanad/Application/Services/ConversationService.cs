using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class ConversationService : IConversationService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ConversationService(
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<ConversationDto>> CreateAsync(
        Guid currentUserId,
        CreateConversationDto dto,
        CancellationToken ct = default)
    {
        var conversation = new Conversation(currentUserId, dto.Title, _dateTimeProvider.UtcNow);
        await _conversationRepository.AddAsync(conversation, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<ConversationDto>.Success(conversation.ToDto());
    }

    public async Task<Result<ConversationDto>> GetByIdAsync(
        int id,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var conversation = await _conversationRepository.GetByIdWithMessagesAsync(id, ct);
        if (conversation is null)
            return Result<ConversationDto>.Failure("Conversation not found", ErrorType.NotFound);

        if (!conversation.IsOwnedBy(currentUserId))
            return Result<ConversationDto>.Failure("Forbidden", ErrorType.Forbidden);

        return Result<ConversationDto>.Success(conversation.ToDto(includeSourceDocs: true));
    }

    public async Task<Result<IReadOnlyList<ConversationDto>>> GetUserConversationsAsync(
        Guid targetUserId,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        if (currentUserId != targetUserId)
            return Result<IReadOnlyList<ConversationDto>>.Failure("Forbidden", ErrorType.Forbidden);

        var conversations = await _conversationRepository.GetByUserIdWithMessagesAsync(targetUserId, ct);
        return Result<IReadOnlyList<ConversationDto>>.Success(
            conversations.Select(c => c.ToDto(includeSourceDocs: false)).ToList());
    }

    public async Task<Result> DeleteAsync(
        int id,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var conversation = await _conversationRepository.GetByIdWithMessagesAsync(id, ct);
        if (conversation is null)
            return Result.Failure("Conversation not found", ErrorType.NotFound);

        if (!conversation.IsOwnedBy(currentUserId))
            return Result.Failure("Forbidden", ErrorType.Forbidden);

        if (conversation.Messages.Count > 0)
            _messageRepository.RemoveRange(conversation.Messages);

        _conversationRepository.Remove(conversation);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Conversation deleted successfully");
    }
}
