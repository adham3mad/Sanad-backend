using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IPermissionService
{
    Task<Result<PermissionDto>> AddAsync(PermissionDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PermissionDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<PermissionDto>> UpdateAsync(Guid id, PermissionDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
