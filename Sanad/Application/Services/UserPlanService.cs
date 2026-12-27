using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Strategies;

namespace Sanad.Application.Services;

public sealed class UserPlanService : IUserPlanService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IPlanResolutionStrategy> _strategies;

    public UserPlanService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IEnumerable<IPlanResolutionStrategy> strategies)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _strategies = strategies;
    }

    public async Task<Result<UserPlanResponseDto>> GetEffectivePlanAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdWithCompanyAsync(userId, ct);
        if (user is null)
            return Result<UserPlanResponseDto>.Failure("User not found.", ErrorType.NotFound);

        var strategy = _strategies.First(s => s.CanHandle(user));
        var resolution = strategy.ResolveEffectivePlan(user);

        return Result<UserPlanResponseDto>.Success(new UserPlanResponseDto
        {
            UserId = user.Id,
            PlanId = resolution.EffectivePlanId,
            Message = resolution.UserCategory
        });
    }

    public async Task<Result<UserPlanResponseDto>> AssignPlanAsync(
        Guid userId,
        Guid? planId,
        CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdWithCompanyAsync(userId, ct);
        if (user is null)
            return Result<UserPlanResponseDto>.Failure("User not found.", ErrorType.NotFound);

        var strategy = _strategies.First(s => s.CanHandle(user));
        var resolution = strategy.ResolveAssignedPlan(user, planId);

        user.AssignPlan(resolution.EffectivePlanId);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<UserPlanResponseDto>.Success(new UserPlanResponseDto
        {
            UserId = user.Id,
            PlanId = user.PlanId,
            Message = resolution.UserCategory
        });
    }
}
