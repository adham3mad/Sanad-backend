using Sanad.Domain.Common;
using Sanad.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class Message : AuditableEntity<Guid>
{
    [Required(ErrorMessage = "Message content is required")]
    public string Content { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Role is required (User or AI)")]
    public string Role { get; protected set; } = string.Empty;

    public string? SourceDocs { get; protected set; }

    [Required]
    public int ConversationId { get; protected set; }

    public virtual Conversation Conversation { get; protected set; } = null!;

    protected Message()
    {
    }

    private Message(int conversationId, string content, string role, string? sourceDocs, DateTime createdAtUtc)
    {
        Id = Guid.NewGuid();
        ConversationId = conversationId;
        Content = content;
        Role = role;
        SourceDocs = sourceDocs;
        CreatedAt = createdAtUtc;
    }

    public static Message CreateUserMessage(int conversationId, string content, string? role, DateTime utcNow)
    {
        return new Message(
            conversationId,
            content.Trim(),
            string.IsNullOrWhiteSpace(role) ? MessageRoles.User : role.Trim(),
            null,
            utcNow);
    }

    public static Message CreateAiMessage(int conversationId, string content, string? sourceDocs, DateTime utcNow)
    {
        return new Message(
            conversationId,
            content,
            MessageRoles.Ai,
            sourceDocs,
            utcNow);
    }
}
