using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;

namespace Sanad.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class ArticleController : BaseApiController
{
    private readonly IArticleService _articleService;

    public ArticleController(IArticleService articleService)
    {
        _articleService = articleService;
    }

    [HttpPost("add-article")]
    public async Task<IActionResult> AddArticle([FromBody] ArticleDto dto, CancellationToken ct) =>
        FromResult(await _articleService.AddAsync(dto, ct));

    [HttpGet("all-articles")]
    public async Task<IActionResult> GetAllArticles(CancellationToken ct) =>
        FromResult(await _articleService.GetAllAsync(ct));

    [HttpGet("get-article-by-id/{id:guid}")]
    public async Task<IActionResult> GetArticleById(Guid id, CancellationToken ct) =>
        FromResult(await _articleService.GetByIdAsync(id, ct));

    [HttpGet("articles-by-law-id/{lawId:guid}")]
    public async Task<IActionResult> GetArticlesByLawId(Guid lawId, CancellationToken ct) =>
        FromResult(await _articleService.GetByLawIdAsync(lawId, ct));

    [HttpPut("update-article/{id:guid}")]
    public async Task<IActionResult> UpdateArticle(Guid id, [FromBody] ArticleDto dto, CancellationToken ct) =>
        FromResult(await _articleService.UpdateAsync(id, dto, ct));

    [HttpDelete("delete-article/{id:guid}")]
    public async Task<IActionResult> DeleteArticle(Guid id, CancellationToken ct) =>
        FromResult(await _articleService.DeleteAsync(id, ct));
}
