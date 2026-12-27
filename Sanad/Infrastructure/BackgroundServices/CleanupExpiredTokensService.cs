using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;

namespace Sanad.Infrastructure.BackgroundServices;

public sealed class CleanupExpiredTokensService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromDays(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<CleanupExpiredTokensService> _logger;

    public CleanupExpiredTokensService(
        IServiceScopeFactory scopeFactory,
        IDateTimeProvider dateTimeProvider,
        ILogger<CleanupExpiredTokensService> logger)
    {
        _scopeFactory = scopeFactory;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Token Cleanup Background Service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while cleaning up expired tokens.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task CleanupAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var tokenRepository = scope.ServiceProvider.GetRequiredService<ITokenRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var now = _dateTimeProvider.UtcNow;
        var expiredTokens = await tokenRepository.GetExpiredTokensAsync(now, ct);

        if (expiredTokens.Count > 0)
        {
            tokenRepository.RemoveRange(expiredTokens);
            await unitOfWork.SaveChangesAsync(ct);
            _logger.LogInformation("Deleted {Count} expired tokens at {Timestamp}.", expiredTokens.Count, now);
        }
        else
        {
            _logger.LogInformation("No expired tokens found.");
        }
    }
}
