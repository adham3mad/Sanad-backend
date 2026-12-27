using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class RolesController : BaseApiController
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpPost("add-role")]
    public async Task<IActionResult> AddRole([FromBody] RoleInputDto dto, CancellationToken ct) =>
        FromResult(await _roleService.AddAsync(dto, ct));

    [HttpGet("all-roles-with-permissions")]
    public async Task<IActionResult> GetRoles(CancellationToken ct) =>
        FromResult(await _roleService.GetAllWithPermissionsAsync(ct));

    [HttpGet("role-by-id-with-permissions/{id:guid}")]
    public async Task<IActionResult> GetRole(Guid id, CancellationToken ct) =>
        FromResult(await _roleService.GetByIdWithPermissionsAsync(id, ct));

    [HttpPut("update-roles/{id:guid}")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] RoleInputDto dto, CancellationToken ct) =>
        FromResult(await _roleService.UpdateAsync(id, dto, ct));

    [HttpDelete("delete-role/{id:guid}")]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken ct) =>
        FromResult(await _roleService.DeleteAsync(id, ct));

    [HttpPost("manage-role-permissions/{roleId:guid}")]
    public async Task<IActionResult> UpdateRolePermissions(
        Guid roleId,
        [FromBody] List<Guid>? permissionIds,
        CancellationToken ct) =>
        FromResult(await _roleService.UpdateRolePermissionsAsync(roleId, permissionIds, ct));
}
