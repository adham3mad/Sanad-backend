using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class PlanDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public int Price { get; set; }
    public int DurationInDays { get; set; }
    public bool IsDefault { get; set; }
}

public sealed class PlanResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Price { get; set; }
    public int DurationInDays { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<CompanyResponseDto>? Companies { get; set; }
}
