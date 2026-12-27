using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Interfaces.Services;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class UsersController : BaseApiController
{
    private readonly IUserService _userService;
    private readonly IUserPlanService _userPlanService;
    private readonly IServiceProviderService _serviceProviderService;
    private readonly ICurrentUserService _currentUserService;

    public UsersController(
        IUserService userService,
        IUserPlanService userPlanService,
        IServiceProviderService serviceProviderService,
        ICurrentUserService currentUserService)
    {
        _userService = userService;
        _userPlanService = userPlanService;
        _serviceProviderService = serviceProviderService;
        _currentUserService = currentUserService;
    }

    [HttpGet("get-all-users")]
    public async Task<IActionResult> GetAllUsers(CancellationToken ct) =>
        FromResult(await _userService.GetAllAsync(ct));

    [HttpGet("get-user-by-id/{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken ct) =>
        FromResult(await _userService.GetByIdAsync(id, ct));

    [HttpGet("service-providers/users")]
    public async Task<IActionResult> GetUsersWithServiceProvider(CancellationToken ct) =>
        FromResult(await _serviceProviderService.GetAllWithUsersAsync(ct));

    [HttpGet("service-providers/users/filter")]
    public async Task<IActionResult> GetServiceProvidersByStatus([FromQuery] bool isActive, CancellationToken ct) =>
        FromResult(await _serviceProviderService.GetByActivationStatusAsync(isActive, ct));

    [HttpPost("add-user")]
    public async Task<IActionResult> AddUser([FromBody] CreateUserDto dto, CancellationToken ct) =>
        FromResult(await _userService.CreateAsync(dto, ct));

    [HttpPut("update-user/{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] CreateUserDto dto, CancellationToken ct) =>
        FromResult(await _userService.UpdateAsync(id, dto, ct));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken ct) =>
        FromResult(await _userService.DeleteAsync(id, ct));

    [HttpPost("request-service-provider")]
    public async Task<IActionResult> CreateRequest([FromBody] InputServiceProviderDto dto, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
            return Unauthorized(new ApiResponse { Success = false, Message = "User not authenticated" });

        return FromResult(await _serviceProviderService.CreateRequestAsync(userId.Value, dto, ct));
    }

    [HttpGet("get-user-plan-by-id/{id:guid}")]
    public async Task<IActionResult> GetEffectivePlan(Guid id, CancellationToken ct) =>
        FromResult(await _userPlanService.GetEffectivePlanAsync(id, ct));

    [HttpPost("add-user-plan-by-id/{id:guid}")]
    public async Task<IActionResult> AssignPlan(Guid id, [FromBody] Guid? planId, CancellationToken ct) =>
        FromResult(await _userPlanService.AssignPlanAsync(id, planId, ct));

    [HttpPost("create-user-company/{userId:guid}")]
    public async Task<IActionResult> CreateCompanyForUser(Guid userId, [FromBody] CompanyDto dto, CancellationToken ct) =>
        FromResult(await _userService.CreateCompanyForUserAsync(userId, dto, ct));
}
