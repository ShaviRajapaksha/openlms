using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenLms.Api.Extensions;
using OpenLms.Application.Users;

namespace OpenLms.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(UserService users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await users.GetAllAsync());

    [HttpPut("{id:guid}/role")]
    public async Task<IActionResult> ChangeRole(Guid id, ChangeRoleRequest request)
    {
        if (id == User.ToCurrentUser().Id)
            return BadRequest(new { message = "You cannot change your own role" });

        return await users.ChangeRoleAsync(id, request.Role) ? NoContent() : NotFound();
    }
}