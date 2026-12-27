using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Common;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
    where TKey : notnull
{
    protected readonly DbEntity Context;
    protected readonly DbSet<TEntity> DbSet;

    public GenericRepository(DbEntity context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default) =>
        await DbSet.FindAsync([id], ct);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default) =>
        await DbSet.ToListAsync(ct);

    public virtual async Task<bool> ExistsAsync(TKey id, CancellationToken ct = default) =>
        await DbSet.AnyAsync(e => e.Id.Equals(id), ct);

    public virtual async Task AddAsync(TEntity entity, CancellationToken ct = default) =>
        await DbSet.AddAsync(entity, ct);

    public virtual void Update(TEntity entity) =>
        DbSet.Update(entity);

    public virtual void Remove(TEntity entity) =>
        DbSet.Remove(entity);

    public virtual void RemoveRange(IEnumerable<TEntity> entities) =>
        DbSet.RemoveRange(entities);
}
