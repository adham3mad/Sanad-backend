using Sanad.Domain.Common;

namespace Sanad.Models.Data;

public class Company : AuditableEntity<Guid>
{
    public string Name { get; protected set; } = string.Empty;
    public string Logo { get; protected set; } = string.Empty;
    public string Address { get; protected set; } = string.Empty;
    public Guid PlanId { get; protected set; }

    public virtual Plan Plan { get; protected set; } = null!;
    public virtual List<User> Users { get; protected set; } = new();

    protected Company()
    {
    }

    public Company(string name, string logo, string address, Guid planId)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(name, logo, address, planId);
    }

    public void Update(string name, string logo, string address, Guid planId)
    {
        Name = name?.Trim() ?? string.Empty;
        Logo = logo?.Trim() ?? string.Empty;
        Address = address?.Trim() ?? string.Empty;
        PlanId = planId;
    }
}
