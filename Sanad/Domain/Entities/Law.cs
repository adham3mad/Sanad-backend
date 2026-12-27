using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class Law : AuditableEntity<Guid>
{
    [Required(ErrorMessage = "Law title is required")]
    public string Title { get; protected set; } = string.Empty;

    public string? Version { get; protected set; }
    public bool IsActive { get; protected set; } = true;
    public DateTime? PublishedDate { get; protected set; }

    public virtual List<Article> Articles { get; protected set; } = new();

    protected Law()
    {
    }

    public Law(string title, string? version = null, bool isActive = true, DateTime? publishedDate = null)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(title, version, isActive, publishedDate);
    }

    public void Update(string title, string? version, bool isActive, DateTime? publishedDate)
    {
        Title = title?.Trim() ?? string.Empty;
        Version = version?.Trim();
        IsActive = isActive;
        PublishedDate = publishedDate;
    }
}
