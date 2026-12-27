using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IRoleService
{
    Task<Result<RoleWithPermissionsDto>> AddAsync(RoleInputDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<RoleWithPermissionsDto>>> GetAllWithPermissionsAsync(CancellationToken ct = default);
    Task<Result<RoleWithPermissionsDto>> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default);
    Task<Result<RoleWithPermissionsDto>> UpdateAsync(Guid id, RoleInputDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<Result> UpdateRolePermissionsAsync(Guid roleId, List<Guid>? permissionIds, CancellationToken ct = default);
}
