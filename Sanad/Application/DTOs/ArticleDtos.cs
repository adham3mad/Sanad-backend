using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class ArticleDto
{
    [Required]
    public string ArticleNumber { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string FullText { get; set; } = string.Empty;

    [Required]
    public Guid LawId { get; set; }
}

public sealed class ArticleResponseDto
{
    public Guid Id { get; set; }
    public string ArticleNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FullText { get; set; } = string.Empty;
    public Guid LawId { get; set; }
    public string? LawTitle { get; set; }
}
