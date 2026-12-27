using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IUserPlanService
{
    Task<Result<UserPlanResponseDto>> GetEffectivePlanAsync(Guid userId, CancellationToken ct = default);
    Task<Result<UserPlanResponseDto>> AssignPlanAsync(Guid userId, Guid? planId, CancellationToken ct = default);
}
