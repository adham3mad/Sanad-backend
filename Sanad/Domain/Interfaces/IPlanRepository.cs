using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IPlanRepository : IRepository<Plan, Guid>
{
    Task<Plan?> GetByIdWithCompaniesAsync(Guid id, CancellationToken ct = default);
    Task<Plan?> GetDefaultPlanAsync(CancellationToken ct = default);
}
