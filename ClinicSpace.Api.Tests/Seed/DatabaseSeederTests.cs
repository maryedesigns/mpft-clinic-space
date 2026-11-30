using ClinicSpace.Api.Data;
using ClinicSpace.Api.Data.Seed;
using ClinicSpace.Api.Models;
using ClinicSpace.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicSpace.Api.Tests.Seed;

[Collection(ApiCollection.Name)]
public class DatabaseSeederTests(ClinicSpaceApiFactory factory)
{
    [Fact]
    public async Task Seeds_the_full_location_hierarchy()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.Equal(11, await db.Regions.CountAsync());
        Assert.Equal(22, await db.Sites.CountAsync());
        Assert.Equal(44, await db.Buildings.CountAsync());

        // Spot-check one full Region → Site → Building path.
        var building = await db.Buildings
            .Include(b => b.Site).ThenInclude(s => s.Region)
            .SingleAsync(b => b.Name == "Juniper House");
        Assert.Equal("Redditch Health & Wellbeing Centre", building.Site.Name);
        Assert.Equal("Worcestershire", building.Site.Region.Name);
    }

    [Fact]
    public async Task Seeds_users_with_correct_roles_and_lower_case_emails()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var users = await db.Users.ToListAsync();

        Assert.Equal(14, users.Count);
        Assert.Equal(4, users.Count(u => u.Role == UserRole.Admin));
        Assert.Equal(10, users.Count(u => u.Role == UserRole.Requester));
        Assert.All(users, u => Assert.Equal(u.Email.ToLowerInvariant(), u.Email));
    }

    [Fact]
    public async Task Stores_hashed_passwords_never_plain_text()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var users = await db.Users.ToListAsync();
        Assert.All(users, u =>
        {
            Assert.NotEqual("Password123!", u.PasswordHash);
            Assert.NotEqual("AdminPass!23", u.PasswordHash);
        });

        var requester = users.Single(u => u.Email == "riley.green@example.nhs.uk");
        Assert.Equal(PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(requester, requester.PasswordHash, "Password123!"));
        Assert.Equal(PasswordVerificationResult.Failed,
            hasher.VerifyHashedPassword(requester, requester.PasswordHash, "wrong-password"));
    }

    [Fact]
    public async Task Running_the_seeder_again_adds_nothing()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

        var hashBefore = (await db.Users.AsNoTracking().FirstAsync(u => u.Email == "pat.jones@example.nhs.uk")).PasswordHash;

        await seeder.SeedAsync(Path.Combine(AppContext.BaseDirectory, "csv-seed-data"));

        Assert.Equal(44, await db.Buildings.CountAsync());
        Assert.Equal(14, await db.Users.CountAsync());
        var hashAfter = (await db.Users.AsNoTracking().FirstAsync(u => u.Email == "pat.jones@example.nhs.uk")).PasswordHash;
        Assert.Equal(hashBefore, hashAfter);   // existing users are not re-hashed/overwritten
    }
}
