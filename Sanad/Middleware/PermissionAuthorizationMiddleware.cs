using Microsoft.AspNetCore.Authorization;
using Sanad.Domain.Interfaces.Services;
using System.Text.Json;

namespace Sanad.Middleware;

public sealed class PermissionAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PermissionAuthorizationMiddleware> _logger;

    public PermissionAuthorizationMiddleware(
        RequestDelegate next,
        ILogger<PermissionAuthorizationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IPermissionAuthorizationService authorizationService,
        ICurrentUserService currentUserService)
    {
        var path = context.Request.Path.Value;
        if (authorizationService.IsPublicPath(path))
        {
            await _next(context);
            return;
        }

        var endpointMetadata = context.GetEndpoint()?.Metadata;
        if (endpointMetadata?.GetMetadata<IAllowAnonymous>() is not null)
        {
            await _next(context);
            return;
        }

        var userId = currentUserService.GetCurrentUserId();
        if (!userId.HasValue || userId.Value == Guid.Empty)
        {
            await WriteErrorAsync(
                context,
                StatusCodes.Status401Unauthorized,
                "Unauthorized: Missing or invalid user identifier.");
            return;
        }

        var endpoint = path!.ToLowerInvariant().TrimEnd('/');
        var method = context.Request.Method.ToUpperInvariant();

        var checkResult = await authorizationService.AuthorizeAsync(
            userId.Value,
            endpoint,
            method,
            context.RequestAborted);

        if (!checkResult.IsAllowed)
        {
            _logger.LogWarning("Authorization denied for user {UserId}: {Reason}", userId.Value, checkResult.ErrorMessage);
            await WriteErrorAsync(
                context,
                checkResult.StatusCode,
                checkResult.ErrorMessage ?? "Forbidden");
            return;
        }

        await _next(context);
    }

    private static async Task WriteErrorAsync(HttpContext context, int status, string message)
    {
        if (!context.Response.HasStarted)
        {
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";
            var errorResponse = new { success = false, status, message };
            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
    }
}

public static class PermissionAuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UsePermissionAuthorization(this IApplicationBuilder builder) =>
        builder.UseMiddleware<PermissionAuthorizationMiddleware>();
}
