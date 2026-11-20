using Microsoft.AspNetCore.Mvc;

namespace AiPortfolioAssistant.Api.Controllers;

[ApiController]
[Route("api/info")]
public sealed class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Name = "AI-Portfolio-Assistant-DotNet",
            Version = "1.0.0"
        });
    }
}