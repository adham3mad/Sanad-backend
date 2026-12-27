using Sanad.Models.Data;

namespace Sanad.Domain.Strategies;

public sealed class IndividualUserPlanStrategy : IPlanResolutionStrategy
{
    public bool CanHandle(User user) => user.Company is null;

    public PlanResolutionResult ResolveEffectivePlan(User user) =>
        new(user.PlanId, "User");

    public PlanResolutionResult ResolveAssignedPlan(User user, Guid? requestedPlanId) =>
        new(requestedPlanId, "User");
}
