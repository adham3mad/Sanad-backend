using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class PlanRepository : GenericRepository<Plan, Guid>, IPlanRepository
{
    public PlanRepository(DbEntity context) : base(context)
    {
    }

    public async Task<Plan?> GetByIdWithCompaniesAsync(Guid id, CancellationToken ct = default) =>
        await DbSet.Include(p => p.Companies).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Plan?> GetDefaultPlanAsync(CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(p => p.IsDefault, ct);
}
