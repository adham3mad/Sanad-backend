using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class RoleInputDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}

public sealed class RoleAssignmentDto
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public sealed class PermissionDto
{
    public Guid? Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Endpoint { get; set; } = string.Empty;

    [Required]
    public string Method { get; set; } = string.Empty;

    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class RoleWithPermissionsDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PermissionDto> Permissions { get; set; } = new();
}
