using ClinicSpace.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Api.Controllers;

[ApiController]
[Route("api/locations")]
public class LocationsController(LocationService locations) : ControllerBase
{
    [HttpGet("regions")]
    public async Task<IActionResult> GetRegions(CancellationToken cancellationToken)
    {
        var regions = await locations.GetRegionsAsync(cancellationToken);
        return Ok(regions);
    }

    [HttpGet("regions/{regionId:int}/sites")]
    public async Task<IActionResult> GetSites(int regionId, CancellationToken cancellationToken)
    {
        var sites = await locations.GetSitesAsync(regionId, cancellationToken);

        if (sites is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Region not found");

        return Ok(sites);
    }

    [HttpGet("sites/{siteId:int}/buildings")]
    public async Task<IActionResult> GetBuildings(int siteId, CancellationToken cancellationToken)
    {
        var buildings = await locations.GetBuildingsAsync(siteId, cancellationToken);

        if (buildings is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Site not found");

        return Ok(buildings);
    }
}
