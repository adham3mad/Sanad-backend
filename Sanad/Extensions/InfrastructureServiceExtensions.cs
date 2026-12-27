using Sanad.Application.Common.Settings;
using Sanad.Domain.Interfaces.Services;
using Sanad.Infrastructure.BackgroundServices;
using Sanad.Infrastructure.Email;
using Sanad.Infrastructure.External;
using Sanad.Infrastructure.Security;

namespace Sanad.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.Configure<FrontendSettings>(configuration.GetSection(FrontendSettings.SectionName));
        services.Configure<AiApiSettings>(configuration.GetSection(AiApiSettings.SectionName));

        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IPermissionCacheService, MemoryPermissionCacheService>();

        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IPermissionAuthorizationService, PermissionAuthorizationService>();
        services.AddScoped<IEmailSender, SendGridEmailSender>();
        services.AddScoped<IEmailTemplateBuilder, EmailTemplateBuilder>();

        services.AddHttpClient<IAiClient, AiApiClient>((serviceProvider, client) =>
        {
            var aiSettings = configuration.GetSection(AiApiSettings.SectionName).Get<AiApiSettings>();
            if (!string.IsNullOrWhiteSpace(aiSettings?.BaseUrl) &&
                Uri.TryCreate(aiSettings.BaseUrl, UriKind.Absolute, out var baseUri))
            {
                client.BaseAddress = baseUri;
            }
        });

        services.AddHostedService<CleanupExpiredTokensService>();

        return services;
    }
}
