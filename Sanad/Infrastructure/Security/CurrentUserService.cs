using Microsoft.AspNetCore.Http;
using Sanad.Domain.Interfaces.Services;
using System.Security.Claims;

namespace Sanad.Infrastructure.Security;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public Guid? GetCurrentUserId()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context is null)
            return null;

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var claim = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (claim is not null && Guid.TryParse(claim.Value, out var claimUserId))
                return claimUserId;
        }

        if (context.Request.Headers.TryGetValue("X-UserId", out var headerValues) &&
            Guid.TryParse(headerValues.ToString(), out var headerUserId))
        {
            return headerUserId;
        }

        return null;
    }
}
