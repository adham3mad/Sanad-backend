using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class LawController : BaseApiController
{
    private readonly ILawService _lawService;

    public LawController(ILawService lawService)
    {
        _lawService = lawService;
    }

    [HttpGet("all-laws")]
    public async Task<IActionResult> GetAllLaws(CancellationToken ct) =>
        FromResult(await _lawService.GetAllAsync(ct));

    [HttpGet("law-by-id/{id:guid}")]
    public async Task<IActionResult> GetLawById(Guid id, CancellationToken ct) =>
        FromResult(await _lawService.GetByIdAsync(id, ct));

    [HttpPost("add-law")]
    public async Task<IActionResult> AddLaw([FromBody] LawDto dto, CancellationToken ct)
    {
        var result = await _lawService.AddAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return Ok(new { success = true, message = result.Message, id = result.Data });
    }

    [HttpPut("update-law/{id:guid}")]
    public async Task<IActionResult> UpdateLaw(Guid id, [FromBody] LawDto dto, CancellationToken ct) =>
        FromResult(await _lawService.UpdateAsync(id, dto, ct));

    [HttpDelete("delete-law/{id:guid}")]
    public async Task<IActionResult> DeleteLaw(Guid id, CancellationToken ct) =>
        FromResult(await _lawService.DeleteAsync(id, ct));
}
