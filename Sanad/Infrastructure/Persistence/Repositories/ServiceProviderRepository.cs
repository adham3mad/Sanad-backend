using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Infrastructure.Persistence.Repositories;

public sealed class ServiceProviderRepository : GenericRepository<ServiceProviderEntity, Guid>, IServiceProviderRepository
{
    public ServiceProviderRepository(DbEntity context) : base(context)
    {
    }

    public async Task<bool> ExistsForUserAsync(Guid userId, CancellationToken ct = default) =>
        await DbSet.AnyAsync(sp => sp.UserId == userId, ct);
}
