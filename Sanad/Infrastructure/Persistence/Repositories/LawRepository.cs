using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class LawRepository : GenericRepository<Law, Guid>, ILawRepository
{
    public LawRepository(DbEntity context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Law>> GetAllWithArticlesAsync(CancellationToken ct = default) =>
        await DbSet.Include(l => l.Articles).ToListAsync(ct);

    public async Task<Law?> GetByIdWithArticlesAsync(Guid id, CancellationToken ct = default) =>
        await DbSet.Include(l => l.Articles).FirstOrDefaultAsync(l => l.Id == id, ct);
}
