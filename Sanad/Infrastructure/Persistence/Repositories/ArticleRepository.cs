using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class ArticleRepository : GenericRepository<Article, Guid>, IArticleRepository
{
    public ArticleRepository(DbEntity context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Article>> GetAllWithLawAsync(CancellationToken ct = default) =>
        await DbSet.Include(a => a.Law).ToListAsync(ct);

    public async Task<Article?> GetByIdWithLawAsync(Guid id, CancellationToken ct = default) =>
        await DbSet.Include(a => a.Law).FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Article>> GetByLawIdAsync(Guid lawId, CancellationToken ct = default) =>
        await DbSet.Where(a => a.LawId == lawId).ToListAsync(ct);
}
