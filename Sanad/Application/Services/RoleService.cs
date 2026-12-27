using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionCacheService _permissionCache;

    public RoleService(
        IRoleRepository roleRepository,
        IPermissionRepository permissionRepository,
        IUnitOfWork unitOfWork,
        IPermissionCacheService permissionCache)
    {
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _unitOfWork = unitOfWork;
        _permissionCache = permissionCache;
    }

    public async Task<Result<RoleWithPermissionsDto>> AddAsync(RoleInputDto dto, CancellationToken ct = default)
    {
        if (await _roleRepository.ExistsByNameAsync(dto.Name, ct))
            return Result<RoleWithPermissionsDto>.Failure("Role name already exists", ErrorType.Conflict);

        var role = new Role(dto.Name, dto.Description);
        await _roleRepository.AddAsync(role, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<RoleWithPermissionsDto>.Success(role.ToDto(), "Role added successfully");
    }

    public async Task<Result<IReadOnlyList<RoleWithPermissionsDto>>> GetAllWithPermissionsAsync(CancellationToken ct = default)
    {
        var roles = await _roleRepository.GetAllWithPermissionsAsync(ct);
        return Result<IReadOnlyList<RoleWithPermissionsDto>>.Success(
            roles.Select(r => r.ToDto()).ToList());
    }

    public async Task<Result<RoleWithPermissionsDto>> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _roleRepository.GetByIdWithPermissionsAsync(id, ct);
        if (role is null)
            return Result<RoleWithPermissionsDto>.Failure("Role not found", ErrorType.NotFound);

        return Result<RoleWithPermissionsDto>.Success(role.ToDto());
    }

    public async Task<Result<RoleWithPermissionsDto>> UpdateAsync(Guid id, RoleInputDto dto, CancellationToken ct = default)
    {
        var role = await _roleRepository.GetByIdAsync(id, ct);
        if (role is null)
            return Result<RoleWithPermissionsDto>.Failure("Role not found", ErrorType.NotFound);

        role.Update(dto.Name, dto.Description);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<RoleWithPermissionsDto>.Success(role.ToDto(), "Role updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _roleRepository.GetByIdWithPermissionsAndUsersAsync(id, ct);
        if (role is null)
            return Result.Failure("Role not found", ErrorType.NotFound);

        if (role.Users.Count > 0)
            return Result.Failure("Cannot delete role assigned to users", ErrorType.Validation);

        role.ClearPermissions();
        _roleRepository.Remove(role);
        await _unitOfWork.SaveChangesAsync(ct);
        _permissionCache.InvalidateAll();

        return Result.Success("Role deleted successfully");
    }

    public async Task<Result> UpdateRolePermissionsAsync(
        Guid roleId,
        List<Guid>? permissionIds,
        CancellationToken ct = default)
    {
        var role = await _roleRepository.GetByIdWithPermissionsAsync(roleId, ct);
        if (role is null)
            return Result.Failure("Role not found", ErrorType.NotFound);

        var permissions = permissionIds is { Count: > 0 }
            ? await _permissionRepository.GetByIdsAsync(permissionIds, ct)
            : Array.Empty<Permission>();

        role.ReplacePermissions(permissions);
        await _unitOfWork.SaveChangesAsync(ct);
        _permissionCache.InvalidateAll();

        return Result.Success("Role permissions updated");
    }
}
