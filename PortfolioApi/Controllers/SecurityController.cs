using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/security")]
public sealed class SecurityController : ControllerBase
{
    private readonly IAntiforgery _antiforgery;

    // Constructor voor dependency injection.
    public SecurityController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    // CSRF-token genereren en teruggeven.
    [HttpGet("csrf")]
    public IActionResult GetCsrfToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            token = tokens.RequestToken
        });
    }
}
