using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PersonalBudgetingAndFinanceApp.Controllers.Api;

// Only authenticated users may request an API security token.
[Authorize]

// Enables REST API controller behavior.
[ApiController]

// Defines the URL used to retrieve the antiforgery token.
[Route("api/antiforgery")]
public class AntiforgeryApiController : ControllerBase
{
    // Service responsible for generating antiforgery tokens.
    private readonly IAntiforgery _antiforgery;

    // Constructor receives the antiforgery service
    // through dependency injection.
    public AntiforgeryApiController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    // GET: api/antiforgery
    // Generates a token for authenticated API requests.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult GetToken()
    {
        // Generate the request token and store the required cookie.
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

        // Return the request token and expected header name.
        return Ok(new
        {
            requestToken = tokens.RequestToken,
            headerName = tokens.HeaderName
        });
    }
}