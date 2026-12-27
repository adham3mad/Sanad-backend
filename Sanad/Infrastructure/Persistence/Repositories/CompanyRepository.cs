using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class CompanyRepository : GenericRepository<Company, Guid>, ICompanyRepository
{
    public CompanyRepository(DbEntity context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Company>> GetAllWithPlanAsync(CancellationToken ct = default) =>
        await DbSet.Include(c => c.Plan).ToListAsync(ct);

    public async Task<Company?> GetByIdWithPlanAsync(Guid id, CancellationToken ct = default) =>
        await DbSet.Include(c => c.Plan).FirstOrDefaultAsync(c => c.Id == id, ct);
}
