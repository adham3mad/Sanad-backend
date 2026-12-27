using Sanad.Application.DTOs;
using Sanad.Models.Data;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Application.Mappings;

public static class EntityMapper
{
    public static ArticleResponseDto ToDto(this Article article) => new()
    {
        Id = article.Id,
        ArticleNumber = article.ArticleNumber,
        Title = article.Title,
        FullText = article.FullText,
        LawId = article.LawId,
        LawTitle = article.Law?.Title
    };

    public static LawResponseDto ToDto(this Law law, bool includeArticles = true) => new()
    {
        Id = law.Id,
        Title = law.Title,
        Version = law.Version,
        IsActive = law.IsActive,
        CreatedAt = law.CreatedAt,
        PublishedDate = law.PublishedDate,
        Articles = includeArticles
            ? law.Articles.Select(a => a.ToDto()).ToList()
            : new List<ArticleResponseDto>()
    };

    public static PlanResponseDto ToDto(this Plan plan, bool includeCompanies = false) => new()
    {
        Id = plan.Id,
        Name = plan.Name,
        Description = plan.Description,
        Price = plan.Price,
        DurationInDays = plan.DurationInDays,
        IsDefault = plan.IsDefault,
        CreatedAt = plan.CreatedAt,
        Companies = includeCompanies
            ? plan.Companies.Select(c => c.ToDto(includePlan: false)).ToList()
            : null
    };

    public static CompanyResponseDto ToDto(this Company company, bool includePlan = true) => new()
    {
        Id = company.Id,
        Name = company.Name,
        Logo = company.Logo,
        Address = company.Address,
        CreatedAt = company.CreatedAt,
        PlanId = company.PlanId,
        Plan = includePlan && company.Plan is not null ? company.Plan.ToDto() : null
    };

    public static PermissionDto ToDto(this Permission permission) => new()
    {
        Id = permission.Id,
        Name = permission.Name,
        Endpoint = permission.Endpoint,
        Method = permission.Method,
        Description = permission.Description,
        CreatedAt = permission.CreatedAt
    };

    public static RoleWithPermissionsDto ToDto(this Role role) => new()
    {
        Id = role.Id,
        Name = role.Name,
        Description = role.Description,
        CreatedAt = role.CreatedAt,
        Permissions = role.Permissions.Select(p => p.ToDto()).ToList()
    };

    public static ServiceProviderDto ToDto(this ServiceProviderEntity sp) => new()
    {
        Id = sp.Id,
        License = sp.License,
        BarNumber = sp.BarNumber,
        Services = sp.Services,
        Specializations = sp.Specializations,
        ExperienceYears = sp.ExperienceYears,
        IsActivated = sp.IsActivated
    };

    public static MessageDto ToDto(this Message message, bool includeSourceDocs = true) => new()
    {
        Id = message.Id,
        Role = message.Role,
        Content = message.Content,
        SourceDocs = includeSourceDocs ? message.SourceDocs : null,
        CreatedAt = message.CreatedAt
    };

    public static ConversationDto ToDto(this Conversation conversation, bool includeSourceDocs = true) => new()
    {
        Id = conversation.Id,
        Title = conversation.Title,
        CreatedAt = conversation.CreatedAt,
        Messages = conversation.Messages.Select(m => m.ToDto(includeSourceDocs)).ToList()
    };

    public static UserDto ToDto(this User user, bool includeConversations = false) => new()
    {
        Name = user.Name,
        Image = user.Image,
        Email = user.Email,
        IsEmailConfirmed = user.IsEmailConfirmed,
        Phone = user.Phone,
        Address = user.Address,
        Role = user.Role is not null ? user.Role.ToDto() : null,
        ServiceProvider = user.ServiceProvider is not null ? user.ServiceProvider.ToDto() : null,
        Conversations = includeConversations
            ? user.Conversations.Select(c => c.ToDto(includeSourceDocs: false)).ToList()
            : null
    };

    public static ServiceProviderUserDto ToServiceProviderUserDto(this User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Address = user.Address,
        Phone = user.Phone,
        RoleName = user.Role?.Name ?? string.Empty,
        ServiceProvider = user.ServiceProvider!.ToDto()
    };
}
