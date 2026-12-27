namespace Sanad.Domain.Strategies;

public sealed record PlanResolutionResult(Guid? EffectivePlanId, string UserCategory);
