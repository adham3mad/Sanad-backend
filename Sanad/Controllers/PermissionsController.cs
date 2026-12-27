using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class PermissionsController : BaseApiController
{
    private readonly IPermissionService _permissionService;

    public PermissionsController(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    [HttpPost("add-permission")]
    public async Task<IActionResult> AddPermission([FromBody] PermissionDto dto, CancellationToken ct) =>
        FromResult(await _permissionService.AddAsync(dto, ct));

    [HttpGet("all-permissions")]
    public async Task<IActionResult> GetPermissions(CancellationToken ct) =>
        FromResult(await _permissionService.GetAllAsync(ct));

    [HttpPut("update-permission/{id:guid}")]
    public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] PermissionDto dto, CancellationToken ct) =>
        FromResult(await _permissionService.UpdateAsync(id, dto, ct));

    [HttpDelete("delete-permission/{id:guid}")]
    public async Task<IActionResult> DeletePermission(Guid id, CancellationToken ct) =>
        FromResult(await _permissionService.DeleteAsync(id, ct));
}
