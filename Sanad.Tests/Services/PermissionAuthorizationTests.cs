using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Sanad.Infrastructure.Security;
using Sanad.Models.Data;
using Sanad.Tests.Fakes;
using Xunit;

namespace Sanad.Tests.Services;

public class PermissionAuthorizationTests
{
    [Theory]
    [InlineData("/api/auth/login", true)]
    [InlineData("/swagger/index.html", true)]
    [InlineData("/health", true)]
    [InlineData("/api/users/get-all-users", false)]
    public void IsPublicPath_IdentifiesPublicEndpoints(string path, bool expected)
    {
        var service = new PermissionAuthorizationService(
            new FakeUserRepository(),
            new FakePermissionCacheService(),
            NullLogger<PermissionAuthorizationService>.Instance);

        Assert.Equal(expected, service.IsPublicPath(path));
    }

    [Fact]
    public async Task AuthorizeAsync_HandlesMissingUser_NoRole_Match_AndDenial()
    {
        var userRepo = new FakeUserRepository();
        var cache = new FakePermissionCacheService();
        var service = new PermissionAuthorizationService(
            userRepo,
            cache,
            NullLogger<PermissionAuthorizationService>.Instance);

        var missing = await service.AuthorizeAsync(Guid.NewGuid(), "/api/users", "GET");
        Assert.False(missing.IsAllowed);
        Assert.Equal(StatusCodes.Status401Unauthorized, missing.StatusCode);

        var rolelessUser = new User("NoRole", "nr@example.com", "hash");
        userRepo.Users.Add(rolelessUser);
        var noRoleResult = await service.AuthorizeAsync(rolelessUser.Id, "/api/users", "GET");
        Assert.False(noRoleResult.IsAllowed);
        Assert.Equal(StatusCodes.Status403Forbidden, noRoleResult.StatusCode);

        var role = new Role("Editor");
        role.AddPermissions([new Permission("Get Laws", "/api/law/all-laws", "GET")]);
        var authorizedUser = new User("Editor", "ed@example.com", "hash");
        authorizedUser.AssignRole(role);
        userRepo.Users.Add(authorizedUser);

        var allowed = await service.AuthorizeAsync(authorizedUser.Id, "/api/law/all-laws", "GET");
        Assert.True(allowed.IsAllowed);

        var denied = await service.AuthorizeAsync(authorizedUser.Id, "/api/law/all-laws", "DELETE");
        Assert.False(denied.IsAllowed);
        Assert.Equal(StatusCodes.Status403Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task MemoryPermissionCacheService_InvalidatesAllEntries()
    {
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        using var cacheService = new MemoryPermissionCacheService(memoryCache);

        var userId = Guid.NewGuid();
        var perms = new[] { new Permission("Read", "/api/law", "GET") };
        cacheService.SetUserPermissions(userId, perms);

        Assert.NotNull(await cacheService.GetUserPermissionsAsync(userId));

        cacheService.InvalidateAll();

        Assert.Null(await cacheService.GetUserPermissionsAsync(userId));
    }
}
