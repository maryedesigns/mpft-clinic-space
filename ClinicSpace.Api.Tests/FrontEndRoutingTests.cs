using System.Net;
using ClinicSpace.Api.Tests.Infrastructure;

namespace ClinicSpace.Api.Tests;

/// <summary>Serving the React app from the API must not weaken or confuse the API itself.</summary>
[Collection(ApiCollection.Name)]
public class FrontEndRoutingTests(ClinicSpaceApiFactory factory)
{
    [Fact]
    public async Task Unknown_api_address_returns_404_problem_not_the_react_page()
    {
        var client = await factory.CreateSignedInClientAsync(TestUsers.RequesterEmail, TestUsers.RequesterPassword);

        var response = await client.GetAsync("/api/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Unknown_api_address_still_requires_sign_in()
    {
        var client = factory.CreateBrowserClient();

        var response = await client.GetAsync("/api/does-not-exist");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Front_end_page_address_is_not_blocked_by_sign_in()
    {
        // /my-requests is a React page, not an API endpoint. The page must load for anyone
        // (so the app can show the sign-in screen); its data is protected by the /api calls.
        var client = factory.CreateBrowserClient();

        var response = await client.GetAsync("/my-requests");

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
