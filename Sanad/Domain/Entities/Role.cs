using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class Role : AuditableEntity<Guid>
{
    [Required(ErrorMessage = "Role name is required")]
    public string Name { get; protected set; } = string.Empty;

    public string? Description { get; protected set; }

    public virtual List<User> Users { get; protected set; } = new();
    public virtual List<Permission> Permissions { get; protected set; } = new();

    protected Role()
    {
    }

    public Role(string name, string? description = null)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(name, description);
    }

    public void Update(string name, string? description)
    {
        Name = name?.Trim() ?? string.Empty;
        Description = description?.Trim();
    }

    public void ReplacePermissions(IEnumerable<Permission> permissions)
    {
        Permissions.Clear();
        AddPermissions(permissions);
    }

    public void AddPermissions(IEnumerable<Permission> permissions)
    {
        var existingIds = Permissions.Select(p => p.Id).ToHashSet();
        foreach (var permission in permissions)
        {
            if (existingIds.Add(permission.Id))
            {
                Permissions.Add(permission);
            }
        }
    }

    public void ClearPermissions()
    {
        Permissions.Clear();
    }
}
