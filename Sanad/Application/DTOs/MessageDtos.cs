using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class MessageDto
{
    public Guid Id { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? SourceDocs { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateMessageDto
{
    public string? Role { get; set; }

    [Required(ErrorMessage = "Content is required")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Conversation ID is required")]
    public int ConversationId { get; set; }
}
