using Sanad.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Sanad.Application.DTOs;

public sealed class UserDto
{
    public string Name { get; set; } = string.Empty;
    public string? Image { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public RoleWithPermissionsDto? Role { get; set; }
    public ServiceProviderDto? ServiceProvider { get; set; }
    public List<ConversationDto>? Conversations { get; set; }
}

public sealed class CreateUserDto
{
    [Required(ErrorMessage = "Password is required")]
    [StrongPassword]
    public string PasswordHash { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters")]
    public string Name { get; set; } = string.Empty;

    public string? Image { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }
    public string? Address { get; set; }
    public RoleAssignmentDto? Role { get; set; }
    public List<Guid>? PermissionIds { get; set; }
    public ServiceProviderDto? ServiceProvider { get; set; }
}

public sealed class UserPlanResponseDto
{
    public Guid UserId { get; set; }
    public Guid? PlanId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class UserCompanyResponseDto
{
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string CompanyAddress { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
