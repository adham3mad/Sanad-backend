using Sanad.Models.Data;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Domain.Interfaces;

public interface IServiceProviderRepository : IRepository<ServiceProviderEntity, Guid>
{
    Task<bool> ExistsForUserAsync(Guid userId, CancellationToken ct = default);
}
