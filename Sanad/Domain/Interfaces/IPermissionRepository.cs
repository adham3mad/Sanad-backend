using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IPermissionRepository : IRepository<Permission, Guid>
{
    Task<bool> ExistsAsync(string name, string endpoint, string method, CancellationToken ct = default);
    Task<Permission?> GetByIdWithRolesAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Permission>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}
