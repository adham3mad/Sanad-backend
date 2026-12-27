using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class PermissionService : IPermissionService
{
    private readonly IPermissionRepository _permissionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionCacheService _permissionCache;

    public PermissionService(
        IPermissionRepository permissionRepository,
        IUnitOfWork unitOfWork,
        IPermissionCacheService permissionCache)
    {
        _permissionRepository = permissionRepository;
        _unitOfWork = unitOfWork;
        _permissionCache = permissionCache;
    }

    public async Task<Result<PermissionDto>> AddAsync(PermissionDto dto, CancellationToken ct = default)
    {
        if (await _permissionRepository.ExistsAsync(dto.Name, dto.Endpoint, dto.Method, ct))
            return Result<PermissionDto>.Failure("Permission already exists", ErrorType.Conflict);

        var permission = new Permission(dto.Name, dto.Endpoint, dto.Method, dto.Description);
        await _permissionRepository.AddAsync(permission, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<PermissionDto>.Success(permission.ToDto(), "Permission added successfully");
    }

    public async Task<Result<IReadOnlyList<PermissionDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var permissions = await _permissionRepository.GetAllAsync(ct);
        return Result<IReadOnlyList<PermissionDto>>.Success(
            permissions.Select(p => p.ToDto()).ToList());
    }

    public async Task<Result<PermissionDto>> UpdateAsync(Guid id, PermissionDto dto, CancellationToken ct = default)
    {
        var permission = await _permissionRepository.GetByIdAsync(id, ct);
        if (permission is null)
            return Result<PermissionDto>.Failure("Permission not found", ErrorType.NotFound);

        permission.Update(dto.Name, dto.Endpoint, dto.Method, dto.Description);
        await _unitOfWork.SaveChangesAsync(ct);
        _permissionCache.InvalidateAll();

        return Result<PermissionDto>.Success(permission.ToDto(), "Permission updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var permission = await _permissionRepository.GetByIdWithRolesAsync(id, ct);
        if (permission is null)
            return Result.Failure("Permission not found", ErrorType.NotFound);

        if (permission.Roles.Count > 0)
            return Result.Failure("Cannot delete permission assigned to roles", ErrorType.Validation);

        _permissionRepository.Remove(permission);
        await _unitOfWork.SaveChangesAsync(ct);
        _permissionCache.InvalidateAll();

        return Result.Success("Permission deleted successfully");
    }
}
