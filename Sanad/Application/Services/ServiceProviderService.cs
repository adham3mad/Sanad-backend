using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Application.Services;

public sealed class ServiceProviderService : IServiceProviderService
{
    private readonly IUserRepository _userRepository;
    private readonly IServiceProviderRepository _serviceProviderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ServiceProviderService(
        IUserRepository userRepository,
        IServiceProviderRepository serviceProviderRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _serviceProviderRepository = serviceProviderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<ServiceProviderUserDto>>> GetAllWithUsersAsync(CancellationToken ct = default)
    {
        var users = await _userRepository.GetUsersWithServiceProviderAsync(isActiveFilter: null, ct);
        return Result<IReadOnlyList<ServiceProviderUserDto>>.Success(
            users.Select(u => u.ToServiceProviderUserDto()).ToList());
    }

    public async Task<Result<IReadOnlyList<ServiceProviderUserDto>>> GetByActivationStatusAsync(
        bool isActive,
        CancellationToken ct = default)
    {
        var users = await _userRepository.GetUsersWithServiceProviderAsync(isActiveFilter: isActive, ct);
        if (users.Count == 0)
        {
            var msg = isActive
                ? "No active service providers found."
                : "No inactive service providers found.";
            return Result<IReadOnlyList<ServiceProviderUserDto>>.Failure(msg, ErrorType.NotFound);
        }

        return Result<IReadOnlyList<ServiceProviderUserDto>>.Success(
            users.Select(u => u.ToServiceProviderUserDto()).ToList());
    }

    public async Task<Result> CreateRequestAsync(
        Guid userId,
        InputServiceProviderDto dto,
        CancellationToken ct = default)
    {
        if (await _serviceProviderRepository.ExistsForUserAsync(userId, ct))
            return Result.Failure("You already have a pending request.", ErrorType.Validation);

        var request = new ServiceProviderEntity(
            userId,
            dto.License,
            dto.BarNumber,
            dto.Services,
            dto.Specializations,
            dto.ExperienceYears,
            isActivated: false);

        await _serviceProviderRepository.AddAsync(request, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Your request has been submitted successfully.");
    }
}
