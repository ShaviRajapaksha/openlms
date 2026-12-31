using Microsoft.AspNetCore.Mvc;

namespace OpenLms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "OpenLMS API is running" });
}