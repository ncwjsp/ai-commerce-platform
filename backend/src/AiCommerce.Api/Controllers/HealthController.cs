using Microsoft.AspNetCore.Mvc;

namespace AiCommerce.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public HealthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            service = _configuration["Application:Name"],
            version = _configuration["Application:Version"]
        });
    }
}