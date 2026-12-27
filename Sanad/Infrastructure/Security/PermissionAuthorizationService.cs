using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Security;

public sealed class PermissionAuthorizationService : IPermissionAuthorizationService
{
    private static readonly string[] PublicPathSegments = ["/api/auth", "/swagger", "/health"];

    private readonly IUserRepository _userRepository;
    private readonly IPermissionCacheService _cacheService;
    private readonly ILogger<PermissionAuthorizationService> _logger;

    public PermissionAuthorizationService(
        IUserRepository userRepository,
        IPermissionCacheService cacheService,
        ILogger<PermissionAuthorizationService> logger)
    {
        _userRepository = userRepository;
        _cacheService = cacheService;
        _logger = logger;
    }

    public bool IsPublicPath(string? path)
    {
        if (string.IsNullOrEmpty(path))
            return true;

        var lowerPath = path.ToLowerInvariant();
        return PublicPathSegments.Any(segment => lowerPath.Contains(segment, StringComparison.Ordinal));
    }

    public async Task<PermissionCheckResult> AuthorizeAsync(
        Guid userId,
        string endpoint,
        string method,
        CancellationToken ct = default)
    {
        var permissions = await _cacheService.GetUserPermissionsAsync(userId);

        if (permissions is null)
        {
            var user = await _userRepository.GetByIdWithRoleAndPermissionsAsync(userId, ct);
            if (user is null)
                return PermissionCheckResult.Deny(StatusCodes.Status401Unauthorized, "User not found.");

            if (user.Role is null)
            {
                _logger.LogWarning("User {UserId} has no role assigned.", userId);
                return PermissionCheckResult.Deny(StatusCodes.Status403Forbidden, "User has no assigned role.");
            }

            if (user.Role.Permissions.Count == 0)
            {
                _logger.LogWarning("User {UserId} with role {Role} has no permissions.", userId, user.Role.Name);
                return PermissionCheckResult.Deny(
                    StatusCodes.Status403Forbidden,
                    "User role has no permissions assigned.");
            }

            permissions = user.Role.Permissions.ToList();
            _cacheService.SetUserPermissions(userId, permissions);
        }

        if (HasMatchingPermission(permissions, endpoint, method))
            return PermissionCheckResult.Allow();

        _logger.LogWarning(
            "Permission denied for user {UserId}. Endpoint: {Endpoint}, Method: {Method}. UserPermissions: {Perms}",
            userId,
            endpoint,
            method,
            string.Join(", ", permissions.Select(p => $"{p.Endpoint} [{p.Method}]")));

        return PermissionCheckResult.Deny(
            StatusCodes.Status403Forbidden,
            $"Forbidden: You don't have permission to access {endpoint} [{method}].");
    }

    private static bool HasMatchingPermission(
        IReadOnlyList<Permission> permissions,
        string endpoint,
        string method) =>
        permissions.Any(p => p.Matches(endpoint, method));
}
