using Sanad.Models.Data;

namespace Sanad.Domain.Strategies;

public sealed class CompanyMemberPlanStrategy : IPlanResolutionStrategy
{
    public bool CanHandle(User user) => user.Company is not null && !user.IsOwner;

    public PlanResolutionResult ResolveEffectivePlan(User user) =>
        new(null, "Company User");

    public PlanResolutionResult ResolveAssignedPlan(User user, Guid? requestedPlanId) =>
        new(null, "Company User");
}
