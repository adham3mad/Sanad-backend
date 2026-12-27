using Sanad.Application.Interfaces;
using Sanad.Application.Services;
using Sanad.Domain.Strategies;

namespace Sanad.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPlanResolutionStrategy, CompanyOwnerPlanStrategy>();
        services.AddScoped<IPlanResolutionStrategy, CompanyMemberPlanStrategy>();
        services.AddScoped<IPlanResolutionStrategy, IndividualUserPlanStrategy>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<ILawService, LawService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserPlanService, UserPlanService>();
        services.AddScoped<IServiceProviderService, ServiceProviderService>();

        return services;
    }
}
