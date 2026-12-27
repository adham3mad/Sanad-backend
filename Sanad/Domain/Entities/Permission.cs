using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Models.Data;

public class Permission : AuditableEntity<Guid>
{
    [Required(ErrorMessage = "Display name is required")]
    public string Name { get; protected set; } = string.Empty;

    [Required(ErrorMessage = "Permission key is required")]
    public string Endpoint { get; protected set; } = string.Empty;

    public string Method { get; protected set; } = string.Empty;
    public string? Description { get; protected set; }

    public virtual List<Role> Roles { get; protected set; } = new();

    protected Permission()
    {
    }

    public Permission(string name, string endpoint, string method, string? description = null)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(name, endpoint, method, description);
    }

    public void Update(string name, string endpoint, string method, string? description)
    {
        Name = name?.Trim() ?? string.Empty;
        Endpoint = (endpoint ?? string.Empty).Trim().ToLowerInvariant();
        Method = (method ?? string.Empty).Trim().ToUpperInvariant();
        Description = description?.Trim();
    }

    public bool Matches(string requestEndpoint, string requestMethod)
    {
        if (string.IsNullOrWhiteSpace(Endpoint) || string.IsNullOrWhiteSpace(Method))
            return false;

        var normalizedRequest = requestEndpoint.Trim().ToLowerInvariant().TrimEnd('/');
        var normalizedPermission = Endpoint.Trim().ToLowerInvariant().TrimEnd('/');
        var normalizedMethod = requestMethod.Trim().ToUpperInvariant();

        return (normalizedRequest.StartsWith(normalizedPermission, StringComparison.Ordinal) ||
                normalizedPermission.StartsWith(normalizedRequest, StringComparison.Ordinal)) &&
               string.Equals(Method, normalizedMethod, StringComparison.OrdinalIgnoreCase);
    }
}
