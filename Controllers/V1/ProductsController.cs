using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Middleware;
using ProductCatalog.Models;

namespace ProductCatalog.Controllers.V1;

[ApiController]
[ApiVersion("1.0", Deprecated = true)]
[ApiVersion("1.1", Deprecated = true)]
[Route("api/v{version:apiVersion}/products")]
[Sunset("2027-01-01")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products =
    [
        new Product { Id = 1, Name = "Widget Pro", Price = 9.99m },
        new Product { Id = 2, Name = "Gadget X", Price = 24.99m },
        new Product { Id = 3, Name = "Device A", Price = 4.49m }
    ];

    [HttpGet]
    [MapToApiVersion("1.0")]
    public IActionResult GetAll() => Ok(_products);

    [HttpGet("{id}")]
    [MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Product> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet]
    [MapToApiVersion("1.1")]
    [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Product>> GetAlV11()
    {
        var response = _products.Select(m => new ProductV11
        {
            Id = m.Id,
            Name = m.Name,
            Price = m.Price,
            StockCount = new Random().Next(1, 100)
        });
        return Ok(response);
    }

    [HttpGet("{id}")]
    [MapToApiVersion("1.1")]
    public IActionResult GetByIdV11(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return NotFound();
        var productV11 = new ProductV11
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockCount = new Random().Next(1, 100)
        };
        return Ok(productV11);
    }
}