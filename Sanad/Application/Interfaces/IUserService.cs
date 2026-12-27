using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IUserService
{
    Task<Result<IReadOnlyList<UserDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<UserDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result> CreateAsync(CreateUserDto dto, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, CreateUserDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<Result<UserCompanyResponseDto>> CreateCompanyForUserAsync(Guid userId, CompanyDto dto, CancellationToken ct = default);
}
