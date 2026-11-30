using ClinicSpace.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Api.Data.Seed;

/// <summary>
/// Idempotent: inserts only missing rows, so it is safe to run on every start-up.
/// Existing users (and their password hashes) are never overwritten.
/// </summary>
public class DatabaseSeeder(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync(string seedDataDirectory, CancellationToken cancellationToken = default)
    {
        await SeedLocationsAsync(Path.Combine(seedDataDirectory, "buildings.csv"), cancellationToken);
        await SeedUsersAsync(Path.Combine(seedDataDirectory, "users.csv"), cancellationToken);
    }

    private async Task SeedLocationsAsync(string path, CancellationToken cancellationToken)
    {
        var rows = CsvReader.Read(path);

        var regions = await db.Regions
            .Include(r => r.Sites).ThenInclude(s => s.Buildings)
            .ToListAsync(cancellationToken);

        int addedRegions = 0, addedSites = 0, addedBuildings = 0;

        foreach (var row in rows)
        {
            var regionName = Required(row, "Region", path);
            var siteName = Required(row, "Site", path);
            var buildingName = Required(row, "Building", path);

            var region = regions.FirstOrDefault(r => Same(r.Name, regionName));
            if (region is null)
            {
                region = new Region { Name = regionName };
                regions.Add(region);
                db.Regions.Add(region);
                addedRegions++;
            }

            var site = region.Sites.FirstOrDefault(s => Same(s.Name, siteName));
            if (site is null)
            {
                site = new Site { Name = siteName, Region = region };
                region.Sites.Add(site);
                addedSites++;
            }

            if (!site.Buildings.Any(b => Same(b.Name, buildingName)))
            {
                site.Buildings.Add(new Building { Name = buildingName, Site = site });
                addedBuildings++;
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Location seed complete: {Regions} regions, {Sites} sites, {Buildings} buildings added.",
            addedRegions, addedSites, addedBuildings);
    }

    private async Task SeedUsersAsync(string path, CancellationToken cancellationToken)
    {
        var rows = CsvReader.Read(path);

        var existingEmails = (await db.Users.Select(u => u.Email).ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = 0;

        foreach (var row in rows)
        {
            var email = NormaliseEmail(Required(row, "Email Address", path));
            if (!existingEmails.Add(email))
                continue;   // already in the database (or duplicated in the file)

            var roleText = Required(row, "Role", path);
            if (!Enum.TryParse<UserRole>(roleText, ignoreCase: true, out var role))
                throw new InvalidDataException($"{Path.GetFileName(path)}: unknown role '{roleText}' for {email}.");

            var user = new User
            {
                FullName = Required(row, "Name", path),
                Email = email,
                Role = role,
                PasswordHash = string.Empty
            };
            user.PasswordHash = passwordHasher.HashPassword(user, Required(row, "Password", path));

            db.Users.Add(user);
            added++;
        }

        await db.SaveChangesAsync(cancellationToken);

        // Deliberately no emails or passwords in the log.
        logger.LogInformation("User seed complete: {Added} users added.", added);
    }

    public static string NormaliseEmail(string email) => email.Trim().ToLowerInvariant();

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static string Required(IReadOnlyDictionary<string, string> row, string column, string path) =>
        row.TryGetValue(column, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidDataException($"{Path.GetFileName(path)}: missing value for column '{column}'.");
}
