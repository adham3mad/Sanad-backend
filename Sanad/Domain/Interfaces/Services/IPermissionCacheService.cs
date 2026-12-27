using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces.Services;

public interface IPermissionCacheService
{
    Task<IReadOnlyList<Permission>?> GetUserPermissionsAsync(Guid userId);
    void SetUserPermissions(Guid userId, IReadOnlyList<Permission> permissions);
    void InvalidateUserPermissions(Guid userId);
    void InvalidateAll();
}
