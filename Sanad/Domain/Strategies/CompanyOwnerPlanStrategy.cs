using Sanad.Models.Data;

namespace Sanad.Domain.Strategies;

public sealed class CompanyOwnerPlanStrategy : IPlanResolutionStrategy
{
    public bool CanHandle(User user) => user.Company is not null && user.IsOwner;

    public PlanResolutionResult ResolveEffectivePlan(User user) =>
        new(user.Company!.PlanId, "Company Owner");

    public PlanResolutionResult ResolveAssignedPlan(User user, Guid? requestedPlanId) =>
        new(user.Company!.PlanId, "Company Owner");
}
