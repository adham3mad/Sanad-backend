using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface ICompanyRepository : IRepository<Company, Guid>
{
    Task<IReadOnlyList<Company>> GetAllWithPlanAsync(CancellationToken ct = default);
    Task<Company?> GetByIdWithPlanAsync(Guid id, CancellationToken ct = default);
}
