using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class Article : BaseEntity<Guid>
{
    [Required(ErrorMessage = "Article number is required")]
    public string ArticleNumber { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Title is required")]
    public string Title { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Full text is required")]
    public string FullText { get; protected set; } = string.Empty;

    [Required]
    public Guid LawId { get; protected set; }

    public virtual Law Law { get; protected set; } = null!;

    protected Article()
    {
    }

    public Article(string articleNumber, string title, string fullText, Guid lawId)
    {
        Id = Guid.NewGuid();
        Update(articleNumber, title, fullText, lawId);
    }

    public void Update(string articleNumber, string title, string fullText, Guid lawId)
    {
        ArticleNumber = articleNumber?.Trim() ?? string.Empty;
        Title = title?.Trim() ?? string.Empty;
        FullText = fullText?.Trim() ?? string.Empty;
        LawId = lawId;
    }
}
