using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class ConversationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<MessageDto> Messages { get; set; } = new();
}

public sealed class CreateConversationDto
{
    public string? Title { get; set; }

    [Required(ErrorMessage = "User ID is required")]
    public Guid UserId { get; set; }
}
