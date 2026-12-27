using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class LawService : ILawService
{
    private readonly ILawRepository _lawRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LawService(ILawRepository lawRepository, IUnitOfWork unitOfWork)
    {
        _lawRepository = lawRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<LawResponseDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var laws = await _lawRepository.GetAllWithArticlesAsync(ct);
        return Result<IReadOnlyList<LawResponseDto>>.Success(
            laws.Select(l => l.ToDto()).ToList());
    }

    public async Task<Result<LawResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var law = await _lawRepository.GetByIdWithArticlesAsync(id, ct);
        if (law is null)
            return Result<LawResponseDto>.Failure("Law not found", ErrorType.NotFound);

        return Result<LawResponseDto>.Success(law.ToDto());
    }

    public async Task<Result<Guid>> AddAsync(LawDto dto, CancellationToken ct = default)
    {
        var law = new Law(dto.Title, dto.Version, dto.IsActive, dto.PublishedDate);
        await _lawRepository.AddAsync(law, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<Guid>.Success(law.Id, "Law added successfully");
    }

    public async Task<Result> UpdateAsync(Guid id, LawDto dto, CancellationToken ct = default)
    {
        var law = await _lawRepository.GetByIdAsync(id, ct);
        if (law is null)
            return Result.Failure("Law not found", ErrorType.NotFound);

        law.Update(dto.Title, dto.Version, dto.IsActive, dto.PublishedDate);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Law updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var law = await _lawRepository.GetByIdAsync(id, ct);
        if (law is null)
            return Result.Failure("Law not found", ErrorType.NotFound);

        _lawRepository.Remove(law);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Law deleted successfully");
    }
}
