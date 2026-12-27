using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class Conversation : AuditableEntity<int>
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
    public string Title { get; protected set; } = string.Empty;

    [Required]
    public Guid User_Id { get; protected set; }

    public virtual User User { get; protected set; } = null!;
    public virtual List<Message> Messages { get; protected set; } = new();

    protected Conversation()
    {
    }

    public Conversation(Guid userId, string? title, DateTime? createdAtUtc = null)
    {
        User_Id = userId;
        Title = string.IsNullOrWhiteSpace(title) ? "New Conversation" : title.Trim();
        CreatedAt = createdAtUtc ?? DateTime.UtcNow;
    }

    public bool IsOwnedBy(Guid userId) => User_Id == userId;
}
