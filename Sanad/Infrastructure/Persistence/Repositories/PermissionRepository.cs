using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class PermissionRepository : GenericRepository<Permission, Guid>, IPermissionRepository
{
    public PermissionRepository(DbEntity context) : base(context)
    {
    }

    public async Task<bool> ExistsAsync(string name, string endpoint, string method, CancellationToken ct = default)
    {
        var normalizedEndpoint = endpoint.Trim().ToLowerInvariant();
        var normalizedMethod = method.Trim().ToUpperInvariant();
        return await DbSet.AnyAsync(
            p => p.Name == name && p.Endpoint == normalizedEndpoint && p.Method == normalizedMethod,
            ct);
    }

    public async Task<Permission?> GetByIdWithRolesAsync(Guid id, CancellationToken ct = default) =>
        await DbSet.Include(p => p.Roles).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Permission>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();
        return await DbSet.Where(p => idList.Contains(p.Id)).ToListAsync(ct);
    }
}
