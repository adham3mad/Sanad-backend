using Microsoft.EntityFrameworkCore;
using Sanad.Domain.Interfaces;
using Sanad.Infrastructure.Persistence;
using Sanad.Infrastructure.Persistence.Repositories;
using Sanad.Models.Data;

namespace Sanad.Extensions;

public static class PersistenceServiceExtensions
{
    public static IServiceCollection AddPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<DbEntity>(options =>
            options.UseNpgsql(configuration.GetConnectionString("cs")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ILawRepository, LawRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<ITokenRepository, TokenRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IServiceProviderRepository, ServiceProviderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
