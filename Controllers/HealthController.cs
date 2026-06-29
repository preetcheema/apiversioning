using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Models;

namespace ProductCatalog.Controllers;

[ApiController]
[ApiVersionNeutral]
[AdvertiseApiVersions("1.0", "2.0", "3.0")]
[Route("api/health")]
public class HealthController:ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status200OK)]
    public ActionResult<HealthStatusResponse> Get()
    {
        return Ok(new HealthStatusResponse { Status = "Healthy" });
    }
}