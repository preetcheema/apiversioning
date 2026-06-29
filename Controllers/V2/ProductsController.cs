using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Models;

namespace ProductCatalog.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/products")]
public class ProductsController : ControllerBase
{
    private static readonly List<ProductV2> _products =
    [
        new ProductV2 { Id = Guid.NewGuid(), Name = "Widget Pro", Price = 9.99m },
        new ProductV2 { Id = Guid.NewGuid(), Name = "Gadget X", Price = 24.99m },
        new ProductV2 { Id = Guid.NewGuid(), Name = "Device A", Price = 4.49m }
    ];

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductV2>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ProductV2>> GetAll() => Ok(_products);

    [HttpGet("{id:Guid}")]
    [ProducesResponseType(typeof(ProductV2), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductV2> GetById(Guid id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }
}