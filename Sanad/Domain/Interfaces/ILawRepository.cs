using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface ILawRepository : IRepository<Law, Guid>
{
    Task<IReadOnlyList<Law>> GetAllWithArticlesAsync(CancellationToken ct = default);
    Task<Law?> GetByIdWithArticlesAsync(Guid id, CancellationToken ct = default);
}
