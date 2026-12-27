using Sanad.Domain.Constants;
using Sanad.Models.Data;
using Xunit;

namespace Sanad.Tests.Domain;

public class DomainEntitiesTests
{
    [Theory]
    [InlineData("/api/users/get-all-users", "GET", true)]
    [InlineData("/api/users/get-all-users/", "get", true)]
    [InlineData("/api/users/get-all-users", "POST", false)]
    [InlineData("/api/laws/all-laws", "GET", false)]
    public void Permission_Matches_NormalizesEndpointAndMethod(string requestPath, string method, bool expected)
    {
        var permission = new Permission("List Users", " /API/Users/Get-All-Users/ ", "get");

        Assert.Equal("/api/users/get-all-users/", permission.Endpoint);
        Assert.Equal("GET", permission.Method);
        Assert.Equal(expected, permission.Matches(requestPath, method));
    }

    [Fact]
    public void Token_IsValid_And_Revoke_WorkAsExpected()
    {
        var now = new DateTime(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc);
        var token = Token.Create(Guid.NewGuid(), "abc", TokenTypes.PasswordReset, now.AddMinutes(30), now);

        Assert.True(token.IsValid(now.AddMinutes(10)));
        Assert.False(token.IsValid(now.AddMinutes(31)));

        token.Revoke();
        Assert.True(token.IsRevoked);
        Assert.False(token.IsValid(now.AddMinutes(10)));
    }

    [Fact]
    public void Conversation_DefaultsEmptyTitle_AndChecksOwnership()
    {
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var conversation = new Conversation(ownerId, "   ");

        Assert.Equal("New Conversation", conversation.Title);
        Assert.True(conversation.IsOwnedBy(ownerId));
        Assert.False(conversation.IsOwnedBy(otherUserId));
    }

    [Fact]
    public void User_DomainMethods_MutateStateCleanly()
    {
        var role = new Role("User");
        var user = new User("Adham", "adham@example.com", "old-hash", role.Id);
        var plan = new Plan("Pro", "Pro plan", 100, 30);
        var company = new Company("Sanad Co", "logo.png", "Cairo", plan.Id);

        Assert.False(user.IsEmailConfirmed);
        user.VerifyEmail();
        Assert.True(user.IsEmailConfirmed);

        user.ChangePassword("new-hash");
        Assert.Equal("new-hash", user.PasswordHash);

        user.AssignCompanyAsOwner(company);
        Assert.True(user.IsOwner);
        Assert.Equal(company.Id, user.CompanyId);
        Assert.Same(company, user.Company);
    }

    [Fact]
    public void Role_PermissionManagement_AvoidsDuplicatesAndReplaces()
    {
        var role = new Role("Admin");
        var p1 = new Permission("Read Users", "/api/users", "GET");
        var p2 = new Permission("Write Users", "/api/users", "POST");

        role.AddPermissions([p1, p1, p2]);
        Assert.Equal(2, role.Permissions.Count);

        role.ReplacePermissions([p2]);
        Assert.Single(role.Permissions);
        Assert.Equal(p2.Id, role.Permissions[0].Id);

        role.ClearPermissions();
        Assert.Empty(role.Permissions);
    }
}
