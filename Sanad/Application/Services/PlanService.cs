using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlanService(IPlanRepository planRepository, IUnitOfWork unitOfWork)
    {
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<PlanResponseDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return Result<IReadOnlyList<PlanResponseDto>>.Success(
            plans.Select(p => p.ToDto()).ToList());
    }

    public async Task<Result<PlanResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdWithCompaniesAsync(id, ct);
        if (plan is null)
            return Result<PlanResponseDto>.Failure("Plan not found", ErrorType.NotFound);

        return Result<PlanResponseDto>.Success(plan.ToDto(includeCompanies: true));
    }

    public async Task<Result<PlanResponseDto>> CreateAsync(PlanDto dto, CancellationToken ct = default)
    {
        var plan = new Plan(dto.Name, dto.Description, dto.Price, dto.DurationInDays, dto.IsDefault);
        await _planRepository.AddAsync(plan, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<PlanResponseDto>.Success(plan.ToDto(), "Plan created successfully");
    }

    public async Task<Result<PlanResponseDto>> UpdateAsync(Guid id, PlanDto dto, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
        if (plan is null)
            return Result<PlanResponseDto>.Failure("Plan not found", ErrorType.NotFound);

        plan.Update(dto.Name, dto.Description, dto.Price, dto.DurationInDays, dto.IsDefault);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<PlanResponseDto>.Success(plan.ToDto(), "Plan updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
        if (plan is null)
            return Result.Failure("Plan not found", ErrorType.NotFound);

        _planRepository.Remove(plan);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Plan deleted successfully");
    }
}
