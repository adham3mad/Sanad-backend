using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Security;

public sealed class MemoryPermissionCacheService : IPermissionCacheService, IDisposable
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private readonly IMemoryCache _cache;
    private readonly object _tokenLock = new();
    private CancellationTokenSource _resetTokenSource = new();

    public MemoryPermissionCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<IReadOnlyList<Permission>?> GetUserPermissionsAsync(Guid userId)
    {
        _cache.TryGetValue(BuildKey(userId), out IReadOnlyList<Permission>? permissions);
        return Task.FromResult(permissions);
    }

    public void SetUserPermissions(Guid userId, IReadOnlyList<Permission> permissions)
    {
        IChangeToken changeToken;
        lock (_tokenLock)
        {
            changeToken = new CancellationChangeToken(_resetTokenSource.Token);
        }

        var options = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(CacheDuration)
            .AddExpirationToken(changeToken);

        _cache.Set(BuildKey(userId), permissions, options);
    }

    public void InvalidateUserPermissions(Guid userId)
    {
        _cache.Remove(BuildKey(userId));
    }

    public void InvalidateAll()
    {
        CancellationTokenSource oldSource;
        lock (_tokenLock)
        {
            oldSource = _resetTokenSource;
            _resetTokenSource = new CancellationTokenSource();
        }

        oldSource.Cancel();
        oldSource.Dispose();
    }

    public void Dispose()
    {
        _resetTokenSource.Dispose();
    }

    private static string BuildKey(Guid userId) => $"user_permissions_{userId}";
}
