using Microsoft.EntityFrameworkCore;

namespace Sanad.Models.Data;

public class DbEntity : DbContext
{
    public DbEntity(DbContextOptions<DbEntity> options)
        : base(options)
    {
    }

    public DbSet<Token> Tokens => Set<Token>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();

    public DbSet<Law> Laws => Set<Law>();
    public DbSet<Article> Articles => Set<Article>();

    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Company> Companies => Set<Company>();

    public DbSet<ServiceProvider> ServiceProviders => Set<ServiceProvider>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DbEntity).Assembly);
    }
}
