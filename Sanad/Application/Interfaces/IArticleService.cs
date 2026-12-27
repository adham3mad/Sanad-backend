using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IArticleService
{
    Task<Result<ArticleResponseDto>> AddAsync(ArticleDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ArticleResponseDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ArticleResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ArticleResponseDto>>> GetByLawIdAsync(Guid lawId, CancellationToken ct = default);
    Task<Result<ArticleResponseDto>> UpdateAsync(Guid id, ArticleDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
