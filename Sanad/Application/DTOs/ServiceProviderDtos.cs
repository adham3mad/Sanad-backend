using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class ServiceProviderDto
{
    public Guid Id { get; set; }
    public string License { get; set; } = string.Empty;
    public string? BarNumber { get; set; }
    public string? Services { get; set; }
    public string? Specializations { get; set; }
    public int ExperienceYears { get; set; }
    public bool IsActivated { get; set; }
}

public sealed class InputServiceProviderDto
{
    public Guid Id { get; set; }

    [Required]
    public string License { get; set; } = string.Empty;

    public string? BarNumber { get; set; }
    public string? Services { get; set; }
    public string? Specializations { get; set; }
    public int ExperienceYears { get; set; }
}

public sealed class ServiceProviderUserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public ServiceProviderDto ServiceProvider { get; set; } = null!;
}
