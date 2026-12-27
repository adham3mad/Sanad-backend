using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Domain.Interfaces.Services;
using Sanad.Models.Data;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Application.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IServiceProviderRepository _serviceProviderRepository;
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IPermissionCacheService _permissionCache;

    public UserService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPermissionRepository permissionRepository,
        IServiceProviderRepository serviceProviderRepository,
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository,
        ICompanyRepository companyRepository,
        IPlanRepository planRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IPermissionCacheService permissionCache)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _serviceProviderRepository = serviceProviderRepository;
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _companyRepository = companyRepository;
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _permissionCache = permissionCache;
    }

    public async Task<Result<IReadOnlyList<UserDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _userRepository.GetAllDetailedAsync(ct);
        return Result<IReadOnlyList<UserDto>>.Success(
            users.Select(u => u.ToDto(includeConversations: false)).ToList());
    }

    public async Task<Result<UserDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdDetailedAsync(id, ct);
        if (user is null)
            return Result<UserDto>.Failure("User not found", ErrorType.NotFound);

        return Result<UserDto>.Success(user.ToDto(includeConversations: true));
    }

    public async Task<Result> CreateAsync(CreateUserDto dto, CancellationToken ct = default)
    {
        var user = new User(
            name: dto.Name,
            email: dto.Email,
            passwordHash: _passwordHasher.Hash(dto.PasswordHash),
            phone: dto.Phone,
            address: dto.Address,
            image: dto.Image,
            isEmailConfirmed: false);

        if (dto.Role is not null)
        {
            var roleResult = await ResolveRoleAsync(dto.Role, updateExistingDetails: false, ct);
            if (!roleResult.IsSuccess)
                return roleResult;

            var role = roleResult.Data!;
            user.AssignRole(role);

            if (dto.PermissionIds is { Count: > 0 })
            {
                var permissions = await _permissionRepository.GetByIdsAsync(dto.PermissionIds, ct);
                role.ReplacePermissions(permissions);
            }
        }

        if (dto.ServiceProvider is not null)
        {
            var sp = new ServiceProviderEntity(
                user.Id,
                dto.ServiceProvider.License,
                dto.ServiceProvider.BarNumber,
                dto.ServiceProvider.Services,
                dto.ServiceProvider.Specializations,
                dto.ServiceProvider.ExperienceYears,
                dto.ServiceProvider.IsActivated);

            user.AssignServiceProvider(sp);
        }

        await _userRepository.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("User created successfully.");
    }

    public async Task<Result> UpdateAsync(Guid id, CreateUserDto dto, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdWithRoleAndServiceProviderAsync(id, ct);
        if (user is null)
            return Result.Failure("User not found.", ErrorType.NotFound);

        user.UpdateProfile(dto.Name, dto.Email, dto.Phone, dto.Address, dto.Image);

        if (dto.Role is not null)
        {
            var roleResult = await ResolveRoleAsync(dto.Role, updateExistingDetails: true, ct);
            if (!roleResult.IsSuccess)
                return roleResult;

            var role = roleResult.Data!;
            user.AssignRole(role);

            if (dto.PermissionIds is { Count: > 0 })
            {
                var permissions = await _permissionRepository.GetByIdsAsync(dto.PermissionIds, ct);
                role.AddPermissions(permissions);
            }
        }

        if (dto.ServiceProvider is not null)
        {
            if (user.ServiceProvider is null)
            {
                var sp = new ServiceProviderEntity(
                    user.Id,
                    dto.ServiceProvider.License,
                    dto.ServiceProvider.BarNumber,
                    dto.ServiceProvider.Services,
                    dto.ServiceProvider.Specializations,
                    dto.ServiceProvider.ExperienceYears,
                    dto.ServiceProvider.IsActivated);

                user.AssignServiceProvider(sp);
            }
            else
            {
                user.ServiceProvider.Update(
                    dto.ServiceProvider.License,
                    dto.ServiceProvider.BarNumber,
                    dto.ServiceProvider.Services,
                    dto.ServiceProvider.Specializations,
                    dto.ServiceProvider.ExperienceYears,
                    dto.ServiceProvider.IsActivated);
            }
        }

        await _unitOfWork.SaveChangesAsync(ct);
        _permissionCache.InvalidateAll();

        return Result.Success("User updated successfully.");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdDetailedAsync(id, ct);
        if (user is null)
            return Result.Failure("User not found.", ErrorType.NotFound);

        if (user.ServiceProvider is not null)
            _serviceProviderRepository.Remove(user.ServiceProvider);

        if (user.Role is not null)
        {
            var usedByOthers = await _userRepository.IsRoleUsedByOtherUsersAsync(user.Role.Id, id, ct);
            if (!usedByOthers)
                _roleRepository.Remove(user.Role);
        }

        if (user.Conversations.Count > 0)
        {
            foreach (var conv in user.Conversations)
            {
                if (conv.Messages.Count > 0)
                    _messageRepository.RemoveRange(conv.Messages);
            }

            _conversationRepository.RemoveRange(user.Conversations);
        }

        _userRepository.Remove(user);
        await _unitOfWork.SaveChangesAsync(ct);
        _permissionCache.InvalidateUserPermissions(id);

        return Result.Success("User, conversations and messages deleted successfully.");
    }

    public async Task<Result<UserCompanyResponseDto>> CreateCompanyForUserAsync(
        Guid userId,
        CompanyDto dto,
        CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is null)
            return Result<UserCompanyResponseDto>.Failure("User not found.", ErrorType.NotFound);

        if (user.CompanyId is not null)
            return Result<UserCompanyResponseDto>.Failure("User already has a company.", ErrorType.Validation);

        var planId = dto.PlanId;
        if (planId == Guid.Empty)
        {
            var defaultPlan = await _planRepository.GetDefaultPlanAsync(ct);
            if (defaultPlan is null)
                return Result<UserCompanyResponseDto>.Failure("No valid plan found for the company.", ErrorType.Validation);

            planId = defaultPlan.Id;
        }
        else if (!await _planRepository.ExistsAsync(planId, ct))
        {
            return Result<UserCompanyResponseDto>.Failure("Invalid PlanId.", ErrorType.Validation);
        }

        var company = new Company(dto.Name, dto.Logo, dto.Address, planId);
        user.AssignCompanyAsOwner(company);

        await _companyRepository.AddAsync(company, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<UserCompanyResponseDto>.Success(new UserCompanyResponseDto
        {
            UserId = user.Id,
            CompanyId = company.Id,
            CompanyName = company.Name,
            CompanyAddress = company.Address,
            Message = "Company created and user set as owner"
        });
    }

    private async Task<Result<Role>> ResolveRoleAsync(
        RoleAssignmentDto roleDto,
        bool updateExistingDetails,
        CancellationToken ct)
    {
        if (roleDto.Id.HasValue && roleDto.Id.Value != Guid.Empty)
        {
            var existingRole = await _roleRepository.GetByIdWithPermissionsAsync(roleDto.Id.Value, ct);
            if (existingRole is null)
                return Result<Role>.Failure("Invalid RoleId", ErrorType.Validation);

            if (updateExistingDetails && !string.IsNullOrWhiteSpace(roleDto.Name))
                existingRole.Update(roleDto.Name, roleDto.Description);

            return Result<Role>.Success(existingRole);
        }

        var newRole = new Role(roleDto.Name ?? string.Empty, roleDto.Description);
        await _roleRepository.AddAsync(newRole, ct);
        return Result<Role>.Success(newRole);
    }
}
