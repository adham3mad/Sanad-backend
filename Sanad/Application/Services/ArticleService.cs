using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;
    private readonly ILawRepository _lawRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ArticleService(
        IArticleRepository articleRepository,
        ILawRepository lawRepository,
        IUnitOfWork unitOfWork)
    {
        _articleRepository = articleRepository;
        _lawRepository = lawRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ArticleResponseDto>> AddAsync(ArticleDto dto, CancellationToken ct = default)
    {
        if (!await _lawRepository.ExistsAsync(dto.LawId, ct))
            return Result<ArticleResponseDto>.Failure("Invalid LawId", ErrorType.Validation);

        var article = new Article(dto.ArticleNumber, dto.Title, dto.FullText, dto.LawId);
        await _articleRepository.AddAsync(article, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<ArticleResponseDto>.Success(article.ToDto(), "Article added successfully");
    }

    public async Task<Result<IReadOnlyList<ArticleResponseDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var articles = await _articleRepository.GetAllWithLawAsync(ct);
        return Result<IReadOnlyList<ArticleResponseDto>>.Success(
            articles.Select(a => a.ToDto()).ToList());
    }

    public async Task<Result<ArticleResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdWithLawAsync(id, ct);
        if (article is null)
            return Result<ArticleResponseDto>.Failure("Article not found", ErrorType.NotFound);

        return Result<ArticleResponseDto>.Success(article.ToDto());
    }

    public async Task<Result<IReadOnlyList<ArticleResponseDto>>> GetByLawIdAsync(Guid lawId, CancellationToken ct = default)
    {
        if (!await _lawRepository.ExistsAsync(lawId, ct))
            return Result<IReadOnlyList<ArticleResponseDto>>.Failure("Law not found", ErrorType.NotFound);

        var articles = await _articleRepository.GetByLawIdAsync(lawId, ct);
        return Result<IReadOnlyList<ArticleResponseDto>>.Success(
            articles.Select(a => a.ToDto()).ToList());
    }

    public async Task<Result<ArticleResponseDto>> UpdateAsync(Guid id, ArticleDto dto, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(id, ct);
        if (article is null)
            return Result<ArticleResponseDto>.Failure("Article not found", ErrorType.NotFound);

        if (!await _lawRepository.ExistsAsync(dto.LawId, ct))
            return Result<ArticleResponseDto>.Failure("Invalid LawId", ErrorType.Validation);

        article.Update(dto.ArticleNumber, dto.Title, dto.FullText, dto.LawId);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<ArticleResponseDto>.Success(article.ToDto(), "Article updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(id, ct);
        if (article is null)
            return Result.Failure("Article not found", ErrorType.NotFound);

        _articleRepository.Remove(article);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Article deleted successfully");
    }
}
