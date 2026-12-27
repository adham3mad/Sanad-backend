using Sanad.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sanad.Models.Data;

public class User : BaseEntity<Guid>
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; protected set; } = string.Empty;

    public string? Image { get; protected set; }

    [Required]
    [EmailAddress]
    public string Email { get; protected set; } = string.Empty;

    [Required]
    public string PasswordHash { get; protected set; } = string.Empty;

    public bool IsEmailConfirmed { get; protected set; }
    public string? Phone { get; protected set; }
    public string? Address { get; protected set; }

    public Guid? PlanId { get; protected set; }
    public virtual Plan? Plan { get; protected set; }

    public Guid? CompanyId { get; protected set; }
    public virtual Company? Company { get; protected set; }

    public bool IsOwner { get; protected set; }

    [ForeignKey(nameof(Role))]
    public Guid Role_Id { get; protected set; }
    public virtual Role Role { get; protected set; } = null!;

    public virtual ServiceProvider? ServiceProvider { get; protected set; }
    public virtual List<Conversation> Conversations { get; protected set; } = new();

    protected User()
    {
    }

    public User(
        string name,
        string email,
        string passwordHash,
        Guid roleId = default,
        string? phone = null,
        string? address = null,
        string? image = null,
        bool isEmailConfirmed = false)
    {
        Id = Guid.NewGuid();
        UpdateProfile(name, email, phone, address, image);
        PasswordHash = passwordHash;
        Role_Id = roleId;
        IsEmailConfirmed = isEmailConfirmed;
    }

    public void UpdateProfile(string name, string email, string? phone, string? address, string? image)
    {
        Name = name?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
        Phone = phone?.Trim();
        Address = address?.Trim();
        Image = image?.Trim();
    }

    public void VerifyEmail()
    {
        IsEmailConfirmed = true;
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
    }

    public void AssignRole(Role role)
    {
        Role = role;
        Role_Id = role.Id;
    }

    public void AssignServiceProvider(ServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

    public void AssignCompanyAsOwner(Company company)
    {
        Company = company;
        CompanyId = company.Id;
        IsOwner = true;
    }

    public void AssignPlan(Guid? planId)
    {
        PlanId = planId;
    }
}
