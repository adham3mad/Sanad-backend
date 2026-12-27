using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IPlanService
{
    Task<Result<IReadOnlyList<PlanResponseDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<PlanResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PlanResponseDto>> CreateAsync(PlanDto dto, CancellationToken ct = default);
    Task<Result<PlanResponseDto>> UpdateAsync(Guid id, PlanDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
