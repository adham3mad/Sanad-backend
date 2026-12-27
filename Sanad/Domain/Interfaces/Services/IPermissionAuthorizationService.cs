namespace Sanad.Domain.Interfaces.Services;

public sealed record PermissionCheckResult(bool IsAllowed, int StatusCode, string? ErrorMessage)
{
    public static PermissionCheckResult Allow() => new(true, 200, null);
    public static PermissionCheckResult Deny(int statusCode, string message) => new(false, statusCode, message);
}

public interface IPermissionAuthorizationService
{
    bool IsPublicPath(string? path);
    Task<PermissionCheckResult> AuthorizeAsync(
        Guid userId,
        string endpoint,
        string method,
        CancellationToken ct = default);
}
