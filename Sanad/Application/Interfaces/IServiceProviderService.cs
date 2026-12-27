using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IServiceProviderService
{
    Task<Result<IReadOnlyList<ServiceProviderUserDto>>> GetAllWithUsersAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<ServiceProviderUserDto>>> GetByActivationStatusAsync(bool isActive, CancellationToken ct = default);
    Task<Result> CreateRequestAsync(Guid userId, InputServiceProviderDto dto, CancellationToken ct = default);
}
