using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenLms.Application.Settings;

namespace OpenLms.Api.Controllers;

[ApiController]
[Route("api/settings")]
public class SettingsController(SettingsService settings) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await settings.GetAsync());

    [HttpPut, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(SettingsRequest request)
    {
        await settings.UpdateAsync(request);
        return NoContent();
    }

    [HttpPost("logo"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> UploadLogo(IFormFile file)
    {
        if (file.Length > 2 * 1024 * 1024) return BadRequest();

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        return await settings.SetLogoAsync(stream.ToArray()) ? NoContent() : BadRequest();
    }
}