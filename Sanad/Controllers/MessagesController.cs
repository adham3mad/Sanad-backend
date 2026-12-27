using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Interfaces.Services;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class MessagesController : BaseApiController
{
    private readonly IMessageService _messageService;
    private readonly ICurrentUserService _currentUserService;

    public MessagesController(IMessageService messageService, ICurrentUserService currentUserService)
    {
        _messageService = messageService;
        _currentUserService = currentUserService;
    }

    [HttpPost("add-message-to-conversation")]
    public async Task<IActionResult> CreateMessage([FromBody] CreateMessageDto dto, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _messageService.CreateMessageAsync(userId.Value, dto, ct));
    }

    [HttpGet("get-message-by-conversationId/{conversationId:int}")]
    public async Task<IActionResult> GetConversationMessages(int conversationId, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _messageService.GetConversationMessagesAsync(conversationId, userId.Value, ct));
    }

    [HttpGet("get-sourcedocs-for-message/{messageId:guid}")]
    public async Task<IActionResult> GetSourceDocs(Guid messageId, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _messageService.GetSourceDocsAsync(messageId, userId.Value, ct));
    }

    [HttpDelete("delete-message-by-id/{messageId:guid}")]
    public async Task<IActionResult> DeleteMessage(Guid messageId, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _messageService.DeleteMessageAsync(messageId, userId.Value, ct));
    }
}
