using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenLms.Application.Interfaces;

namespace OpenLms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(new { status = "OK", courses = await db.Courses.CountAsync() });
}