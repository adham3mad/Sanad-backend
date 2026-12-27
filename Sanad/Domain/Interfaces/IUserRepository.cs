using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IUserRepository : IRepository<User, Guid>
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetAllDetailedAsync(CancellationToken ct = default);
    Task<User?> GetByIdDetailedAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByIdWithRoleAndServiceProviderAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByIdWithRoleAndPermissionsAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByIdWithCompanyAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetUsersWithServiceProviderAsync(bool? isActiveFilter = null, CancellationToken ct = default);
    Task<bool> IsRoleUsedByOtherUsersAsync(Guid roleId, Guid excludedUserId, CancellationToken ct = default);
}
