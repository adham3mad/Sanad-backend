using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class LawDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Version { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? PublishedDate { get; set; }
}

public sealed class LawResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Version { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedDate { get; set; }
    public List<ArticleResponseDto> Articles { get; set; } = new();
}
