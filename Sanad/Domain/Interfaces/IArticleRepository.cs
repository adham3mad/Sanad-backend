using Sanad.Models.Data;

namespace Sanad.Domain.Interfaces;

public interface IArticleRepository : IRepository<Article, Guid>
{
    Task<IReadOnlyList<Article>> GetAllWithLawAsync(CancellationToken ct = default);
    Task<Article?> GetByIdWithLawAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Article>> GetByLawIdAsync(Guid lawId, CancellationToken ct = default);
}
