using AiCommerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AiCommerce.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private static readonly Category Electronics =
        new("Electronics");

    private static readonly Product[] _products =
    {
        new Product(
            "Mechanical Keyboard",
            2490m,
            10,
            Electronics.Id
        ),
        new Product(
            "Wireless Mouse",
            1290m,
            20,
            Electronics.Id
        ),
        new Product(
            "USB-C Hub",
            890m,
            15,
            Electronics.Id
        )
    };

    [HttpGet]
    public IActionResult Get()
    {
        var response = _products.Select(product => new
        {
            product.Id,
            product.Name,
            product.Price,
            product.Stock,
            product.CategoryId,
            InStock = product.IsInStock()
        });

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var product = _products.FirstOrDefault(
            product => product.Id == id
        );

        if (product is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            product.Id,
            product.Name,
            product.Price,
            product.Stock,
            product.CategoryId,
            InStock = product.IsInStock()
        });
    }

    [HttpGet("out-of-stock")]
    public IActionResult GetOutOfStock()
    {
        var products = _products
            .Where(product => !product.IsInStock())
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Price,
                product.Stock,
                product.CategoryId,
                InStock = product.IsInStock()
            });

        return Ok(products);
    }
}