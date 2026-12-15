using Microsoft.AspNetCore.Mvc;

namespace AiCommerce.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{


    [HttpGet]
    public IActionResult Get()
    {
        var products = new[]
        {
            new { id = 1, name = "Product A", price = 100 },
            new { id = 2, name = "Product B", price = 200 }
        };

        return Ok(products);
    }
}