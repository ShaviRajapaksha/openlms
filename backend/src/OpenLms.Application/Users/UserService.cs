using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using OpenLms.Application.Interfaces;
using OpenLms.Domain.Entities;

namespace OpenLms.Application.Users;

public record UserDto(Guid Id, string FullName, string Email, string Role);

public record ChangeRoleRequest(
    [Required, AllowedValues("Student", "Instructor", "Admin")] string Role);

public class UserService(IAppDbContext db)
{
    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await db.Users.OrderBy(u => u.FullName).ToListAsync();

        return users
            .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role.ToString()))
            .ToList();
    }

    public async Task<bool> ChangeRoleAsync(Guid id, string role)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return false;

        user.Role = Enum.Parse<UserRole>(role);
        await db.SaveChangesAsync();
        return true;
    }
}