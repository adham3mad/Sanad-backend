using Microsoft.Extensions.Logging.Abstractions;
using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Services;
using Sanad.Domain.Constants;
using Sanad.Domain.Interfaces.Services;
using Sanad.Tests.Fakes;
using Xunit;

namespace Sanad.Tests.Services;

public class ConversationAndMessageServiceTests
{
    private readonly FakeConversationRepository _convRepo = new();
    private readonly FakeMessageRepository _msgRepo = new();
    private readonly FakeUnitOfWork _uow = new();
    private readonly FakeAiClient _aiClient = new();
    private readonly FakeDateTimeProvider _clock = new();
    private readonly ConversationService _conversationService;
    private readonly MessageService _messageService;

    public ConversationAndMessageServiceTests()
    {
        _conversationService = new ConversationService(_convRepo, _msgRepo, _uow, _clock);
        _messageService = new MessageService(
            _convRepo,
            _msgRepo,
            _uow,
            _aiClient,
            _clock,
            NullLogger<MessageService>.Instance);
    }

    [Fact]
    public async Task Conversation_EnforcesOwnershipOnReadAndDelete()
    {
        var owner = Guid.NewGuid();
        var stranger = Guid.NewGuid();

        var created = await _conversationService.CreateAsync(owner, new CreateConversationDto { Title = "Case 1", UserId = owner });
        Assert.True(created.IsSuccess);

        var deniedGet = await _conversationService.GetByIdAsync(created.Data!.Id, stranger);
        Assert.False(deniedGet.IsSuccess);
        Assert.Equal(ErrorType.Forbidden, deniedGet.ErrorType);

        var deniedDelete = await _conversationService.DeleteAsync(created.Data.Id, stranger);
        Assert.False(deniedDelete.IsSuccess);
        Assert.Equal(ErrorType.Forbidden, deniedDelete.ErrorType);

        var allowedDelete = await _conversationService.DeleteAsync(created.Data.Id, owner);
        Assert.True(allowedDelete.IsSuccess);
        Assert.Empty(_convRepo.Conversations);
    }

    [Fact]
    public async Task CreateMessage_PersistsUserAndAiMessages_AndReturnsSourceDocs()
    {
        var owner = Guid.NewGuid();
        var created = await _conversationService.CreateAsync(owner, new CreateConversationDto { Title = "Legal Q", UserId = owner });

        _aiClient.ResponseToReturn = new AiApiResponse
        {
            status = 200,
            response = "According to Article 5...",
            source_docs = "Labor Law Art. 5"
        };

        var reply = await _messageService.CreateMessageAsync(owner, new CreateMessageDto
        {
            ConversationId = created.Data!.Id,
            Content = "What does article 5 say?"
        });

        Assert.True(reply.IsSuccess);
        Assert.Equal(MessageRoles.Ai, reply.Data!.Role);
        Assert.Equal("According to Article 5...", reply.Data.Content);
        Assert.Equal("Labor Law Art. 5", reply.Data.SourceDocs);
        Assert.Equal(2, _msgRepo.Messages.Count);

        var docs = await _messageService.GetSourceDocsAsync(reply.Data.Id, owner);
        Assert.True(docs.IsSuccess);
        Assert.Equal("Labor Law Art. 5", docs.Data);
    }
}
