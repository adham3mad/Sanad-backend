using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface ICompanyService
{
    Task<Result<IReadOnlyList<CompanyResponseDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<CompanyResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<CompanyResponseDto>> CreateAsync(CompanyDto dto, CancellationToken ct = default);
    Task<Result<CompanyResponseDto>> UpdateAsync(Guid id, CompanyDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
