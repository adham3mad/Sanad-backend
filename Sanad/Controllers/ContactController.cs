using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.Application.DTOs;
using Sanad.Application.Interfaces;

namespace Sanad.Controllers;

[Route("api/[controller]")]
public sealed class ContactController : BaseApiController
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpPost("contact-us")]
    [AllowAnonymous]
    public async Task<IActionResult> ContactUs([FromBody] ContactUsDto dto, CancellationToken ct) =>
        FromResult(await _contactService.SubmitContactRequestAsync(dto, ct));
}
