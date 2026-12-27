using Sanad.Models.Data;

namespace Sanad.Domain.Strategies;

public interface IPlanResolutionStrategy
{
    bool CanHandle(User user);
    PlanResolutionResult ResolveEffectivePlan(User user);
    PlanResolutionResult ResolveAssignedPlan(User user, Guid? requestedPlanId);
}
