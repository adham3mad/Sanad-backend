using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class ServiceProvider : BaseEntity<Guid>
{
    [Required(ErrorMessage = "License number is required")]
    public string License { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Bar number is required")]
    public string BarNumber { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Services is required")]
    public string Services { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Specializations is required")]
    public string Specializations { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "ExperienceYears is required")]
    public int ExperienceYears { get; protected set; }

    public bool IsActivated { get; protected set; }

    [Required]
    public Guid UserId { get; protected set; }

    public virtual User User { get; protected set; } = null!;

    protected ServiceProvider()
    {
    }

    public ServiceProvider(
        Guid userId,
        string license,
        string? barNumber,
        string? services,
        string? specializations,
        int experienceYears,
        bool isActivated = false)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Update(license, barNumber, services, specializations, experienceYears, isActivated);
    }

    public void Update(
        string license,
        string? barNumber,
        string? services,
        string? specializations,
        int experienceYears,
        bool isActivated)
    {
        License = license?.Trim() ?? string.Empty;
        BarNumber = barNumber?.Trim() ?? string.Empty;
        Services = services?.Trim() ?? string.Empty;
        Specializations = specializations?.Trim() ?? string.Empty;
        ExperienceYears = experienceYears;
        IsActivated = isActivated;
    }

    public void SetActivation(bool isActivated)
    {
        IsActivated = isActivated;
    }
}
