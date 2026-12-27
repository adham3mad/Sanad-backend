using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sanad.Models.Data;

public class Token : AuditableEntity<Guid>
{
    [Required]
    public Guid UserId { get; protected set; }

    [ForeignKey(nameof(UserId))]
    public virtual User User { get; protected set; } = null!;

    [Required]
    public string TokenValue { get; protected set; } = string.Empty;

    [Required]
    public string TokenType { get; protected set; } = string.Empty;

    [Required]
    public DateTime ExpiryDate { get; protected set; }

    public bool IsRevoked { get; protected set; }

    protected Token()
    {
    }

    private Token(Guid userId, string tokenValue, string tokenType, DateTime expiryDate, DateTime createdAtUtc)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        TokenValue = tokenValue;
        TokenType = tokenType;
        ExpiryDate = expiryDate;
        CreatedAt = createdAtUtc;
        IsRevoked = false;
    }

    public static Token Create(Guid userId, string tokenValue, string tokenType, DateTime expiryDate, DateTime createdAtUtc)
    {
        return new Token(userId, tokenValue, tokenType, expiryDate, createdAtUtc);
    }

    public bool IsValid(DateTime utcNow) => !IsRevoked && ExpiryDate >= utcNow;

    public void Revoke()
    {
        IsRevoked = true;
    }
}
