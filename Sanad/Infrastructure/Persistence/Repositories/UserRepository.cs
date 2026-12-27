using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : GenericRepository<User, Guid>, IUserRepository
{
    public UserRepository(DbEntity context) : base(context)
    {
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        await DbSet.AnyAsync(u => u.Email == email, ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken ct = default) =>
        await DbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<IReadOnlyList<User>> GetAllDetailedAsync(CancellationToken ct = default) =>
        await DbSet
            .Include(u => u.Role)
                .ThenInclude(r => r.Permissions)
            .Include(u => u.ServiceProvider)
            .Include(u => u.Conversations)
                .ThenInclude(c => c.Messages)
            .ToListAsync(ct);

    public async Task<User?> GetByIdDetailedAsync(Guid id, CancellationToken ct = default) =>
        await DbSet
            .Include(u => u.Role)
                .ThenInclude(r => r.Permissions)
            .Include(u => u.ServiceProvider)
            .Include(u => u.Conversations)
                .ThenInclude(c => c.Messages)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByIdWithRoleAndServiceProviderAsync(Guid id, CancellationToken ct = default) =>
        await DbSet
            .Include(u => u.ServiceProvider)
            .Include(u => u.Role)
                .ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByIdWithRoleAndPermissionsAsync(Guid id, CancellationToken ct = default) =>
        await DbSet
            .Include(u => u.Role)
                .ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByIdWithCompanyAsync(Guid id, CancellationToken ct = default) =>
        await DbSet
            .Include(u => u.Company)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<User>> GetUsersWithServiceProviderAsync(
        bool? isActiveFilter = null,
        CancellationToken ct = default)
    {
        var query = DbSet
            .Include(u => u.Role)
            .Include(u => u.ServiceProvider)
            .Where(u => u.ServiceProvider != null);

        if (isActiveFilter.HasValue)
            query = query.Where(u => u.ServiceProvider!.IsActivated == isActiveFilter.Value);

        return await query.ToListAsync(ct);
    }

    public async Task<bool> IsRoleUsedByOtherUsersAsync(
        Guid roleId,
        Guid excludedUserId,
        CancellationToken ct = default) =>
        await DbSet.AnyAsync(u => u.Id != excludedUserId && u.Role_Id == roleId, ct);
}
