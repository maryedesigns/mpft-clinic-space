using ClinicSpace.Api.Data;
using ClinicSpace.Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicSpace.Api.Tests.Requests;

/// <summary>Builds valid request bodies for tests (callers override the field under test).</summary>
public static class RequestTestData
{
    public record LocationPath(int RegionId, int SiteId, int BuildingId);

    public static async Task<LocationPath> PathForAsync(ClinicSpaceApiFactory factory, string buildingName)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var b = await db.Buildings.Include(x => x.Site).SingleAsync(x => x.Name == buildingName);
        return new LocationPath(b.Site.RegionId, b.SiteId, b.Id);
    }

    /// <summary>UK local time string the way the browser's date-time input sends it.</summary>
    public static string FutureTime(int daysAhead, int hour) =>
        DateTime.Today.AddDays(daysAhead).AddHours(hour).ToString("yyyy-MM-ddTHH:mm:ss");

    public static Dictionary<string, object?> ValidBody(LocationPath path) => new()
    {
        ["costCode"] = "ABC-123",
        ["budgetHolderName"] = "Dr Sam Budget",
        ["budgetHolderEmail"] = "sam.budget@example.nhs.uk",
        ["regionId"] = path.RegionId,
        ["siteId"] = path.SiteId,
        ["buildingId"] = path.BuildingId,
        ["startDateTime"] = FutureTime(30, 9),
        ["endDateTime"] = FutureTime(30, 12),
        ["sinkRequired"] = true,
        ["clinicalCouchRequired"] = false,
        ["additionalRequirements"] = "Wheelchair accessible room please.",
        ["acceptTerms"] = true
    };
}
