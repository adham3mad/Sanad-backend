using Sanad.Application.Common;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;
using Sanad.Application.Mappings;
using Sanad.Domain.Interfaces;
using Sanad.Models.Data;

namespace Sanad.Application.Services;

public sealed class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompanyService(
        ICompanyRepository companyRepository,
        IPlanRepository planRepository,
        IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<CompanyResponseDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var companies = await _companyRepository.GetAllWithPlanAsync(ct);
        return Result<IReadOnlyList<CompanyResponseDto>>.Success(
            companies.Select(c => c.ToDto()).ToList());
    }

    public async Task<Result<CompanyResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var company = await _companyRepository.GetByIdWithPlanAsync(id, ct);
        if (company is null)
            return Result<CompanyResponseDto>.Failure("Company not found", ErrorType.NotFound);

        return Result<CompanyResponseDto>.Success(company.ToDto());
    }

    public async Task<Result<CompanyResponseDto>> CreateAsync(CompanyDto dto, CancellationToken ct = default)
    {
        if (!await _planRepository.ExistsAsync(dto.PlanId, ct))
            return Result<CompanyResponseDto>.Failure("Invalid PlanId", ErrorType.Validation);

        var company = new Company(dto.Name, dto.Logo, dto.Address, dto.PlanId);
        await _companyRepository.AddAsync(company, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<CompanyResponseDto>.Success(company.ToDto(), "Company created successfully");
    }

    public async Task<Result<CompanyResponseDto>> UpdateAsync(Guid id, CompanyDto dto, CancellationToken ct = default)
    {
        var company = await _companyRepository.GetByIdAsync(id, ct);
        if (company is null)
            return Result<CompanyResponseDto>.Failure("Company not found", ErrorType.NotFound);

        if (!await _planRepository.ExistsAsync(dto.PlanId, ct))
            return Result<CompanyResponseDto>.Failure("Invalid PlanId", ErrorType.Validation);

        company.Update(dto.Name, dto.Logo, dto.Address, dto.PlanId);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<CompanyResponseDto>.Success(company.ToDto(), "Company updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var company = await _companyRepository.GetByIdAsync(id, ct);
        if (company is null)
            return Result.Failure("Company not found", ErrorType.NotFound);

        _companyRepository.Remove(company);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success("Company deleted successfully");
    }
}
