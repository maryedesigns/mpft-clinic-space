using ClinicSpace.Api.Data;
using ClinicSpace.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Api.Services;

public class LocationService(AppDbContext db)
{
    public Task<List<LocationOption>> GetRegionsAsync(CancellationToken cancellationToken = default) =>
        db.Regions.AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new LocationOption(r.Id, r.Name))
            .ToListAsync(cancellationToken);

    /// <summary>Sites in a region, or null if the region does not exist.</summary>
    public async Task<List<LocationOption>?> GetSitesAsync(int regionId, CancellationToken cancellationToken = default)
    {
        if (!await db.Regions.AnyAsync(r => r.Id == regionId, cancellationToken))
            return null;

        return await db.Sites.AsNoTracking()
            .Where(s => s.RegionId == regionId)
            .OrderBy(s => s.Name)
            .Select(s => new LocationOption(s.Id, s.Name))
            .ToListAsync(cancellationToken);
    }

    /// <summary>Buildings on a site, or null if the site does not exist.</summary>
    public async Task<List<LocationOption>?> GetBuildingsAsync(int siteId, CancellationToken cancellationToken = default)
    {
        if (!await db.Sites.AnyAsync(s => s.Id == siteId, cancellationToken))
            return null;

        return await db.Buildings.AsNoTracking()
            .Where(b => b.SiteId == siteId)
            .OrderBy(b => b.Name)
            .Select(b => new LocationOption(b.Id, b.Name))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// The browser can send any combination of ids, so check that the building is on the site
    /// and the site is in the region.
    /// </summary>
    public Task<bool> IsValidSelectionAsync(int regionId, int siteId, int buildingId, CancellationToken cancellationToken = default) =>
        db.Buildings.AnyAsync(
            b => b.Id == buildingId && b.SiteId == siteId && b.Site.RegionId == regionId,
            cancellationToken);
}
