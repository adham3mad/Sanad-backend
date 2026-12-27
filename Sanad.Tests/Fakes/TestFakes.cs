using Sanad.Application.Common.Settings;
using Sanad.Application.DTOs;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Tests.Fakes;

public sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveChangesCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        SaveChangesCount++;
        return Task.FromResult(1);
    }
}

public sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc);
}

public sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => $"hashed:{password}";
    public bool Verify(string password, string passwordHash) => passwordHash == $"hashed:{password}";
}

public sealed class FakeTokenService : ITokenService
{
    private int _counter;

    public string GenerateJwtToken(User user, DateTime expiresAtUtc) =>
        $"jwt:{user.Id}:{expiresAtUtc:O}";

    public string GenerateSecureToken() =>
        $"secure-token-{++_counter}";
}

public sealed class FakeEmailSender : IEmailSender
{
    public List<(string To, string Subject, string Html, string? Plain, string? ToName)> SentEmails { get; } = new();
    public bool ShouldSucceed { get; set; } = true;

    public Task<bool> SendEmailAsync(
        string toEmail,
        string subject,
        string htmlContent,
        string? plainTextContent = null,
        string? toName = null,
        CancellationToken ct = default)
    {
        SentEmails.Add((toEmail, subject, htmlContent, plainTextContent, toName));
        return Task.FromResult(ShouldSucceed);
    }
}

public sealed class FakeAiClient : IAiClient
{
    public AiApiResponse? ResponseToReturn { get; set; }
    public Exception? ExceptionToThrow { get; set; }
    public List<string> Queries { get; } = new();

    public Task<AiApiResponse?> QueryAsync(string query, CancellationToken ct = default)
    {
        Queries.Add(query);
        if (ExceptionToThrow is not null)
            throw ExceptionToThrow;

        return Task.FromResult(ResponseToReturn);
    }
}

public sealed class FakePermissionCacheService : IPermissionCacheService
{
    private readonly Dictionary<Guid, IReadOnlyList<Permission>> _store = new();
    public int InvalidateAllCount { get; private set; }

    public Task<IReadOnlyList<Permission>?> GetUserPermissionsAsync(Guid userId) =>
        Task.FromResult(_store.TryGetValue(userId, out var perms) ? perms : null);

    public void SetUserPermissions(Guid userId, IReadOnlyList<Permission> permissions) =>
        _store[userId] = permissions;

    public void InvalidateUserPermissions(Guid userId) =>
        _store.Remove(userId);

    public void InvalidateAll()
    {
        InvalidateAllCount++;
        _store.Clear();
    }
}

public sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<User>>(Users.ToList());

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.Any(u => u.Id == id));

    public Task AddAsync(User entity, CancellationToken ct = default)
    {
        Users.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(User entity) { }
    public void Remove(User entity) => Users.Remove(entity);
    public void RemoveRange(IEnumerable<User> entities)
    {
        foreach (var e in entities.ToList()) Users.Remove(e);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(Users.Any(u => u.Email == email));

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Email == email));

    public Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Email == email));

    public Task<IReadOnlyList<User>> GetAllDetailedAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<User>>(Users.ToList());

    public Task<User?> GetByIdDetailedAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByIdWithRoleAndServiceProviderAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByIdWithRoleAndPermissionsAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByIdWithCompanyAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<IReadOnlyList<User>> GetUsersWithServiceProviderAsync(bool? isActiveFilter = null, CancellationToken ct = default)
    {
        var query = Users.Where(u => u.ServiceProvider is not null);
        if (isActiveFilter.HasValue)
            query = query.Where(u => u.ServiceProvider!.IsActivated == isActiveFilter.Value);
        return Task.FromResult<IReadOnlyList<User>>(query.ToList());
    }

    public Task<bool> IsRoleUsedByOtherUsersAsync(Guid roleId, Guid excludedUserId, CancellationToken ct = default) =>
        Task.FromResult(Users.Any(u => u.Id != excludedUserId && u.Role_Id == roleId));
}

public sealed class FakeRoleRepository : IRoleRepository
{
    public List<Role> Roles { get; } = new();

    public Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Roles.FirstOrDefault(r => r.Id == id));

    public Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Role>>(Roles.ToList());

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Roles.Any(r => r.Id == id));

    public Task AddAsync(Role entity, CancellationToken ct = default)
    {
        Roles.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(Role entity) { }
    public void Remove(Role entity) => Roles.Remove(entity);
    public void RemoveRange(IEnumerable<Role> entities)
    {
        foreach (var e in entities.ToList()) Roles.Remove(e);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default) =>
        Task.FromResult(Roles.Any(r => r.Name == name));

    public Task<Role?> GetByNameAsync(string name, CancellationToken ct = default) =>
        Task.FromResult(Roles.FirstOrDefault(r => r.Name == name));

    public Task<IReadOnlyList<Role>> GetAllWithPermissionsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Role>>(Roles.ToList());

    public Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Roles.FirstOrDefault(r => r.Id == id));

    public Task<Role?> GetByIdWithPermissionsAndUsersAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Roles.FirstOrDefault(r => r.Id == id));
}

public sealed class FakeTokenRepository : ITokenRepository
{
    public List<Token> Tokens { get; } = new();

    public Task<Token?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Tokens.FirstOrDefault(t => t.Id == id));

    public Task<IReadOnlyList<Token>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Token>>(Tokens.ToList());

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Tokens.Any(t => t.Id == id));

    public Task AddAsync(Token entity, CancellationToken ct = default)
    {
        Tokens.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(Token entity) { }
    public void Remove(Token entity) => Tokens.Remove(entity);
    public void RemoveRange(IEnumerable<Token> entities)
    {
        foreach (var e in entities.ToList()) Tokens.Remove(e);
    }

    public Task<IReadOnlyList<Token>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Token>>(Tokens.Where(t => t.UserId == userId).ToList());

    public Task<IReadOnlyList<Token>> GetByUserIdAndValueAsync(Guid userId, string tokenValue, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Token>>(Tokens.Where(t => t.UserId == userId && t.TokenValue == tokenValue).ToList());

    public Task<Token?> GetValidTokenAsync(Guid userId, string tokenType, string tokenValue, CancellationToken ct = default) =>
        Task.FromResult(Tokens.FirstOrDefault(t =>
            t.UserId == userId &&
            t.TokenType == tokenType &&
            t.TokenValue == tokenValue &&
            !t.IsRevoked));

    public Task<IReadOnlyList<Token>> GetExpiredTokensAsync(DateTime utcNow, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Token>>(Tokens.Where(t => t.ExpiryDate < utcNow).ToList());
}

public sealed class FakeConversationRepository : IConversationRepository
{
    private int _nextId = 1;
    public List<Conversation> Conversations { get; } = new();

    public Task<Conversation?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Conversations.FirstOrDefault(c => c.Id == id));

    public Task<IReadOnlyList<Conversation>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Conversation>>(Conversations.ToList());

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Conversations.Any(c => c.Id == id));

    public Task AddAsync(Conversation entity, CancellationToken ct = default)
    {
        if (entity.Id == 0)
        {
            typeof(Conversation).GetProperty(nameof(Conversation.Id))!.SetValue(entity, _nextId++);
        }
        Conversations.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(Conversation entity) { }
    public void Remove(Conversation entity) => Conversations.Remove(entity);
    public void RemoveRange(IEnumerable<Conversation> entities)
    {
        foreach (var e in entities.ToList()) Conversations.Remove(e);
    }

    public Task<Conversation?> GetByIdWithMessagesAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Conversations.FirstOrDefault(c => c.Id == id));

    public Task<IReadOnlyList<Conversation>> GetByUserIdWithMessagesAsync(Guid userId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Conversation>>(
            Conversations.Where(c => c.User_Id == userId).OrderByDescending(c => c.CreatedAt).ToList());
}

public sealed class FakeMessageRepository : IMessageRepository
{
    public List<Message> Messages { get; } = new();

    public Task<Message?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Messages.FirstOrDefault(m => m.Id == id));

    public Task<IReadOnlyList<Message>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Message>>(Messages.ToList());

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Messages.Any(m => m.Id == id));

    public Task AddAsync(Message entity, CancellationToken ct = default)
    {
        Messages.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(Message entity) { }
    public void Remove(Message entity) => Messages.Remove(entity);
    public void RemoveRange(IEnumerable<Message> entities)
    {
        foreach (var e in entities.ToList()) Messages.Remove(e);
    }

    public Task<IReadOnlyList<Message>> GetByConversationIdAsync(int conversationId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Message>>(
            Messages.Where(m => m.ConversationId == conversationId).OrderBy(m => m.CreatedAt).ToList());
}
