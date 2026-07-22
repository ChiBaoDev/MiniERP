using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;

namespace MiniERP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(ApiResponse.Ok(
            "API is running.",
            "API health check successfully"));
    }
}
