using Microsoft.Extensions.Logging;
using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class MessageService : IMessageService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAiClient _aiClient;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<MessageService> _logger;

    public MessageService(
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository,
        IUnitOfWork unitOfWork,
        IAiClient aiClient,
        IDateTimeProvider dateTimeProvider,
        ILogger<MessageService> logger)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _unitOfWork = unitOfWork;
        _aiClient = aiClient;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    public async Task<Result<MessageDto>> CreateMessageAsync(
        Guid currentUserId,
        CreateMessageDto dto,
        CancellationToken ct = default)
    {
        if (dto.ConversationId <= 0)
            return Result<MessageDto>.Failure("ConversationId is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(dto.Content))
            return Result<MessageDto>.Failure("Content is required", ErrorType.Validation);

        var conversation = await _conversationRepository.GetByIdAsync(dto.ConversationId, ct);
        if (conversation is null)
            return Result<MessageDto>.Failure("Conversation not found", ErrorType.NotFound);

        if (!conversation.IsOwnedBy(currentUserId))
            return Result<MessageDto>.Failure("Forbidden", ErrorType.Forbidden);

        var userMessage = Message.CreateUserMessage(
            dto.ConversationId,
            dto.Content,
            dto.Role,
            _dateTimeProvider.UtcNow);

        await _messageRepository.AddAsync(userMessage, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        AiApiResponse? aiResponse = null;
        try
        {
            aiResponse = await _aiClient.QueryAsync(dto.Content, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI call failed for conversation {ConversationId}", dto.ConversationId);
        }

        var aiText = aiResponse?.response ?? aiResponse?.answer ?? "No response from AI.";
        var aiMessage = Message.CreateAiMessage(
            dto.ConversationId,
            aiText,
            aiResponse?.source_docs,
            _dateTimeProvider.UtcNow);

        await _messageRepository.AddAsync(aiMessage, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<MessageDto>.Success(aiMessage.ToDto());
    }

    public async Task<Result<IReadOnlyList<MessageDto>>> GetConversationMessagesAsync(
        int conversationId,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId, ct);
        if (conversation is null)
            return Result<IReadOnlyList<MessageDto>>.Failure("Conversation not found", ErrorType.NotFound);

        if (!conversation.IsOwnedBy(currentUserId))
            return Result<IReadOnlyList<MessageDto>>.Failure("Forbidden", ErrorType.Forbidden);

        var messages = await _messageRepository.GetByConversationIdAsync(conversationId, ct);
        return Result<IReadOnlyList<MessageDto>>.Success(
            messages.Select(m => m.ToDto()).ToList());
    }

    public async Task<Result<string>> GetSourceDocsAsync(
        Guid messageId,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var message = await _messageRepository.GetByIdAsync(messageId, ct);
        if (message is null)
            return Result<string>.Failure("Message not found", ErrorType.NotFound);

        var conversation = await _conversationRepository.GetByIdAsync(message.ConversationId, ct);
        if (conversation is null || !conversation.IsOwnedBy(currentUserId))
            return Result<string>.Failure("Forbidden", ErrorType.Forbidden);

        if (string.IsNullOrWhiteSpace(message.SourceDocs))
            return Result<string>.Failure("No source docs available", ErrorType.NotFound);

        return Result<string>.Success(message.SourceDocs);
    }

    public async Task<Result> DeleteMessageAsync(
        Guid messageId,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var message = await _messageRepository.GetByIdAsync(messageId, ct);
        if (message is null)
            return Result.Failure("Message not found", ErrorType.NotFound);

        var conversation = await _conversationRepository.GetByIdAsync(message.ConversationId, ct);
        if (conversation is null || !conversation.IsOwnedBy(currentUserId))
            return Result.Failure("Forbidden", ErrorType.Forbidden);

        _messageRepository.Remove(message);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Message deleted successfully");
    }
}
