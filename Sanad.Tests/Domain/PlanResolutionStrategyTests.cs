using Sanad.Application.Services;
using Sanad.Domain.Strategies;
using Sanad.Models.Data;
using Sanad.Tests.Fakes;
using Xunit;

namespace Sanad.Tests.Domain;

public class PlanResolutionStrategyTests
{
    private readonly IPlanResolutionStrategy[] _strategies =
    [
        new CompanyOwnerPlanStrategy(),
        new CompanyMemberPlanStrategy(),
        new IndividualUserPlanStrategy()
    ];

    [Fact]
    public async Task CompanyOwner_UsesCompanyPlan_ForEffectiveAndAssignedPlan()
    {
        var companyPlanId = Guid.NewGuid();
        var requestedPlanId = Guid.NewGuid();
        var company = new Company("Firm", "logo.png", "Cairo", companyPlanId);
        var user = new User("Owner", "owner@example.com", "hash");
        user.AssignCompanyAsOwner(company);

        var userRepo = new FakeUserRepository();
        userRepo.Users.Add(user);
        var uow = new FakeUnitOfWork();
        var service = new UserPlanService(userRepo, uow, _strategies);

        var effective = await service.GetEffectivePlanAsync(user.Id);
        Assert.True(effective.IsSuccess);
        Assert.Equal(companyPlanId, effective.Data!.PlanId);
        Assert.Equal("Company Owner", effective.Data.Message);

        var assigned = await service.AssignPlanAsync(user.Id, requestedPlanId);
        Assert.True(assigned.IsSuccess);
        Assert.Equal(companyPlanId, assigned.Data!.PlanId);
        Assert.Equal(companyPlanId, user.PlanId);
        Assert.Equal(1, uow.SaveChangesCount);
    }

    [Fact]
    public async Task CompanyMember_AlwaysGetsNullPlan()
    {
        var company = new Company("Firm", "logo.png", "Cairo", Guid.NewGuid());
        var user = new User("Member", "member@example.com", "hash");
        // Set company without owner flag using reflection for test setup
        typeof(User).GetProperty(nameof(User.Company))!.SetValue(user, company);
        typeof(User).GetProperty(nameof(User.CompanyId))!.SetValue(user, company.Id);

        var userRepo = new FakeUserRepository();
        userRepo.Users.Add(user);
        var service = new UserPlanService(userRepo, new FakeUnitOfWork(), _strategies);

        var effective = await service.GetEffectivePlanAsync(user.Id);
        Assert.True(effective.IsSuccess);
        Assert.Null(effective.Data!.PlanId);
        Assert.Equal("Company User", effective.Data.Message);

        var assigned = await service.AssignPlanAsync(user.Id, Guid.NewGuid());
        Assert.True(assigned.IsSuccess);
        Assert.Null(assigned.Data!.PlanId);
        Assert.Null(user.PlanId);
    }

    [Fact]
    public async Task IndividualUser_UsesOwnPlan_AndAcceptsRequestedPlan()
    {
        var requestedPlanId = Guid.NewGuid();
        var user = new User("Solo", "solo@example.com", "hash");

        var userRepo = new FakeUserRepository();
        userRepo.Users.Add(user);
        var service = new UserPlanService(userRepo, new FakeUnitOfWork(), _strategies);

        var assigned = await service.AssignPlanAsync(user.Id, requestedPlanId);
        Assert.True(assigned.IsSuccess);
        Assert.Equal(requestedPlanId, assigned.Data!.PlanId);
        Assert.Equal("User", assigned.Data.Message);

        var effective = await service.GetEffectivePlanAsync(user.Id);
        Assert.True(effective.IsSuccess);
        Assert.Equal(requestedPlanId, effective.Data!.PlanId);
    }
}
