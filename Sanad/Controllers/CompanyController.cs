using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;

namespace Sanad.Controllers;

[Route("api/Companie")]
[Authorize]
public sealed class CompanyController : BaseApiController
{
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet("get-all-companies")]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        FromResult(await _companyService.GetAllAsync(ct));

    [HttpGet("get-company-by-id/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        FromResult(await _companyService.GetByIdAsync(id, ct));

    [HttpPost("creat-new-company")]
    public async Task<IActionResult> Create([FromBody] CompanyDto dto, CancellationToken ct) =>
        FromResult(await _companyService.CreateAsync(dto, ct));

    [HttpPut("edit-company-by-id/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CompanyDto dto, CancellationToken ct) =>
        FromResult(await _companyService.UpdateAsync(id, dto, ct));

    [HttpDelete("delete-company-by-id/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        FromResult(await _companyService.DeleteAsync(id, ct));
}
