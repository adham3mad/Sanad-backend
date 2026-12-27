using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class CompanyDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Logo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Guid PlanId { get; set; }
}

public sealed class CompanyResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid PlanId { get; set; }
    public PlanResponseDto? Plan { get; set; }
}
