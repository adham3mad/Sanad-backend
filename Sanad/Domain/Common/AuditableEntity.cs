namespace Sanad.Domain.Common;

public abstract class AuditableEntity<TKey> : BaseEntity<TKey> where TKey : notnull
{
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
}
