using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IRoleRepository : IRepository<Role, Guid>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    Task<Role?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyList<Role>> GetAllWithPermissionsAsync(CancellationToken ct = default);
    Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default);
    Task<Role?> GetByIdWithPermissionsAndUsersAsync(Guid id, CancellationToken ct = default);
}
