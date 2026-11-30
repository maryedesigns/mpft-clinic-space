using System.Net;
using System.Net.Http.Json;
using ClinicSpace.Api.Data;
using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Services;
using ClinicSpace.Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicSpace.Api.Tests.Locations;

[Collection(ApiCollection.Name)]
public class LocationsTests(ClinicSpaceApiFactory factory)
{
    private Task<HttpClient> SignedInClient() =>
        factory.CreateSignedInClientAsync(TestUsers.RequesterEmail, TestUsers.RequesterPassword);

    [Theory]
    [InlineData("/api/locations/regions")]
    [InlineData("/api/locations/regions/1/sites")]
    [InlineData("/api/locations/sites/1/buildings")]
    public async Task Location_endpoints_require_sign_in(string url)
    {
        var response = await factory.CreateBrowserClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Regions_are_returned_sorted_by_name()
    {
        var client = await SignedInClient();

        var regions = await client.GetFromJsonAsync<List<LocationOption>>("/api/locations/regions");

        Assert.NotNull(regions);
        Assert.Equal(11, regions.Count);
        Assert.Equal(regions.Select(r => r.Name).Order(StringComparer.Ordinal), regions.Select(r => r.Name));
    }

    [Fact]
    public async Task Dependent_selection_walks_region_to_site_to_building()
    {
        var client = await SignedInClient();

        var regions = await client.GetFromJsonAsync<List<LocationOption>>("/api/locations/regions");
        var worcestershire = regions!.Single(r => r.Name == "Worcestershire");

        var sites = await client.GetFromJsonAsync<List<LocationOption>>(
            $"/api/locations/regions/{worcestershire.Id}/sites");
        Assert.Equal(["Redditch Health & Wellbeing Centre", "Worcester Riverside Clinic"], sites!.Select(s => s.Name));

        var redditch = sites!.Single(s => s.Name.StartsWith("Redditch"));
        var buildings = await client.GetFromJsonAsync<List<LocationOption>>(
            $"/api/locations/sites/{redditch.Id}/buildings");
        Assert.Equal(["Juniper House", "Yew House"], buildings!.Select(b => b.Name));
    }

    [Theory]
    [InlineData("/api/locations/regions/999999/sites")]
    [InlineData("/api/locations/sites/999999/buildings")]
    public async Task Unknown_region_or_site_returns_404(string url)
    {
        var client = await SignedInClient();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Selection_check_accepts_a_matching_path_and_rejects_a_mismatched_one()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var service = scope.ServiceProvider.GetRequiredService<LocationService>();

        var juniper = await db.Buildings.Include(b => b.Site).SingleAsync(b => b.Name == "Juniper House");
        var alder = await db.Buildings.Include(b => b.Site).SingleAsync(b => b.Name == "Alder House"); // Staffordshire

        Assert.True(await service.IsValidSelectionAsync(juniper.Site.RegionId, juniper.SiteId, juniper.Id));

        // Building from a different site/region than the one selected.
        Assert.False(await service.IsValidSelectionAsync(juniper.Site.RegionId, juniper.SiteId, alder.Id));
        // Correct site and building, wrong region.
        Assert.False(await service.IsValidSelectionAsync(alder.Site.RegionId, juniper.SiteId, juniper.Id));
    }
}
