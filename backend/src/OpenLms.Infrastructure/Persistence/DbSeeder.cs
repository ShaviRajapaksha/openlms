using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenLms.Application.Interfaces;
using OpenLms.Domain.Entities;

namespace OpenLms.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var db = provider.GetRequiredService<AppDbContext>();
        var config = provider.GetRequiredService<IConfiguration>();
        var passwords = provider.GetRequiredService<IPasswordService>();

        var email = config["Admin:Email"]?.Trim().ToLowerInvariant();
        var password = config["Admin:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) return;
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;

        var admin = new User { FullName = "Admin", Email = email, Role = UserRole.Admin };
        admin.PasswordHash = passwords.Hash(admin, password);
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}