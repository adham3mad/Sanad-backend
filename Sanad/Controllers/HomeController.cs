using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sanad.Controllers;

[Route("/")]
[AllowAnonymous]
public sealed class HomeController : BaseApiController
{
    [HttpGet]
    public IActionResult Index() =>
        Ok(new
        {
            message = "Sanad API is running successfully",
            swagger = "/swagger"
        });
}
