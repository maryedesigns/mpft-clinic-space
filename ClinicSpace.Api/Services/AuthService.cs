using System.Security.Claims;
using ClinicSpace.Api.Data;
using ClinicSpace.Api.Data.Seed;
using ClinicSpace.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Api.Services;

// In a live NHS environment, sign-in would use Microsoft Entra ID instead.
public class AuthService(AppDbContext db, IPasswordHasher<User> passwordHasher)
{
    public async Task<User?> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        // Emails are stored in lower case, so "Pat.Jones@..." and "pat.jones@..." match.
        var normalisedEmail = DatabaseSeeder.NormaliseEmail(email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == normalisedEmail, cancellationToken);

        if (user is null)
            return null;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        return result == PasswordVerificationResult.Failed ? null : user;
    }

    public Task<User?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    public static ClaimsPrincipal CreatePrincipal(User user, string authenticationScheme)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationScheme));
    }
}
