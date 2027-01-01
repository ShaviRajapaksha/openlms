using Microsoft.EntityFrameworkCore;
using OpenLms.Application.Interfaces;
using OpenLms.Domain.Entities;

namespace OpenLms.Application.Auth;

public class AuthService(IAppDbContext db, IPasswordService passwords, ITokenService tokens)
{
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email)) return null;

        var user = new User { FullName = request.FullName.Trim(), Email = email };
        user.PasswordHash = passwords.Hash(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return ToResponse(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !passwords.Verify(user, request.Password)) return null;
        return ToResponse(user);
    }

    private AuthResponse ToResponse(User user) =>
        new(tokens.CreateToken(user), user.FullName, user.Role.ToString());
}