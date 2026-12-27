using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface ILawService
{
    Task<Result<IReadOnlyList<LawResponseDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<LawResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(LawDto dto, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, LawDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
