using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Interfaces.Services;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class ConversationsController : BaseApiController
{
    private readonly IConversationService _conversationService;
    private readonly ICurrentUserService _currentUserService;

    public ConversationsController(
        IConversationService conversationService,
        ICurrentUserService currentUserService)
    {
        _conversationService = conversationService;
        _currentUserService = currentUserService;
    }

    [HttpPost("add-conversation")]
    public async Task<IActionResult> CreateConversation([FromBody] CreateConversationDto dto, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        var result = await _conversationService.CreateAsync(userId.Value, dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedAtAction(
            nameof(GetConversation),
            new { id = result.Data!.Id },
            new ApiResponse<ConversationDto> { Success = true, Data = result.Data });
    }

    [HttpGet("get-conversation-by-id/{id:int}")]
    public async Task<IActionResult> GetConversation(int id, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _conversationService.GetByIdAsync(id, userId.Value, ct));
    }

    [HttpGet("get-user-conversations/{userId:guid}")]
    public async Task<IActionResult> GetUserConversations(Guid userId, CancellationToken ct)
    {
        var currentUserId = _currentUserService.GetCurrentUserId();
        if (!currentUserId.HasValue || currentUserId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _conversationService.GetUserConversationsAsync(userId, currentUserId.Value, ct));
    }

    [HttpDelete("delete-conversation/{id:int}")]
    public async Task<IActionResult> DeleteConversation(int id, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid user." });

        return FromResult(await _conversationService.DeleteAsync(id, userId.Value, ct));
    }
}
