using Sanad.Domain.Common;

namespace Sanad.Models.Data;

public class Plan : AuditableEntity<Guid>
{
    public string Name { get; protected set; } = string.Empty;
    public string Description { get; protected set; } = string.Empty;
    public int Price { get; protected set; }
    public int DurationInDays { get; protected set; }
    public bool IsDefault { get; protected set; }

    public virtual List<Company> Companies { get; protected set; } = new();

    protected Plan()
    {
    }

    public Plan(string name, string description, int price, int durationInDays, bool isDefault = false)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(name, description, price, durationInDays, isDefault);
    }

    public void Update(string name, string description, int price, int durationInDays, bool isDefault)
    {
        Name = name?.Trim() ?? string.Empty;
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        DurationInDays = durationInDays;
        IsDefault = isDefault;
    }
}
