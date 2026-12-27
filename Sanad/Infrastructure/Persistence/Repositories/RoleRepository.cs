using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class RoleRepository : GenericRepository<Role, Guid>, IRoleRepository
{
    public RoleRepository(DbEntity context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default) =>
        await DbSet.AnyAsync(r => r.Name == name, ct);

    public async Task<Role?> GetByNameAsync(string name, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(r => r.Name == name, ct);

    public async Task<IReadOnlyList<Role>> GetAllWithPermissionsAsync(CancellationToken ct = default) =>
        await DbSet.Include(r => r.Permissions).ToListAsync(ct);

    public async Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default) =>
        await DbSet.Include(r => r.Permissions).FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<Role?> GetByIdWithPermissionsAndUsersAsync(Guid id, CancellationToken ct = default) =>
        await DbSet
            .Include(r => r.Permissions)
            .Include(r => r.Users)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
}
