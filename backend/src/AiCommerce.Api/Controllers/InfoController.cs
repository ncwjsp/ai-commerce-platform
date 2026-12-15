using Microsoft.AspNetCore.Mvc;

namespace AiCommerce.Api.Controllers;

[ApiController]
[Route("api/info")]
public class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            project = "AI Commerce Platform",
            phase = 1,
            lab = "1.1",
            framework = ".NET 10",
            environment = "Development"
        });
    }
}