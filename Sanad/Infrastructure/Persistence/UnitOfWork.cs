using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DbEntity _context;

    public UnitOfWork(DbEntity context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
