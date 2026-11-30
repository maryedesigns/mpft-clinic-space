using System.Net;
using System.Net.Http.Json;
using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using static ClinicSpace.Api.Tests.Requests.RequestTestData;

namespace ClinicSpace.Api.Tests.Requests;

// The test database is shared across tests, so tests check the ids they created rather than total counts.
[Collection(ApiCollection.Name)]
public class RequesterRequestTests(ClinicSpaceApiFactory factory)
{
    private Task<HttpClient> Requester() =>
        factory.CreateSignedInClientAsync(TestUsers.RequesterEmail, TestUsers.RequesterPassword);

    private Task<HttpClient> OtherRequester() =>
        factory.CreateSignedInClientAsync(TestUsers.OtherRequesterEmail, TestUsers.OtherRequesterPassword);

    private Task<HttpClient> Admin() =>
        factory.CreateSignedInClientAsync(TestUsers.AdminEmail, TestUsers.AdminPassword);

    private async Task<RequestDetailsResponse> CreateAsync(HttpClient client, Dictionary<string, object?>? body = null)
    {
        body ??= ValidBody(await PathForAsync(factory, "Juniper House"));
        var response = await client.PostAsJsonAsync("/api/requests", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<RequestDetailsResponse>())!;
    }

    private async Task<ValidationProblemDetails> PostExpecting400(Action<Dictionary<string, object?>> change)
    {
        var client = await Requester();
        var body = ValidBody(await PathForAsync(factory, "Juniper House"));
        change(body);

        var response = await client.PostAsJsonAsync("/api/requests", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ValidationProblemDetails>())!;
    }

    [Fact]
    public async Task Valid_request_is_stored_as_Submitted_with_the_requesters_details()
    {
        var client = await Requester();
        var body = ValidBody(await PathForAsync(factory, "Juniper House"));

        var response = await client.PostAsJsonAsync("/api/requests", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<RequestDetailsResponse>())!;
        Assert.Equal($"/api/requests/{created.Id}", response.Headers.Location!.AbsolutePath);

        Assert.Equal("Submitted", created.Status);
        Assert.Equal($"CSR-{created.Id:D6}", created.Reference);
        Assert.Equal("Riley Green", created.RequesterName);
        Assert.Equal(TestUsers.RequesterEmail, created.RequesterEmail);
        Assert.Equal("Worcestershire", created.RegionName);
        Assert.Equal("Redditch Health & Wellbeing Centre", created.SiteName);
        Assert.Equal("Juniper House", created.BuildingName);
        Assert.True(created.SinkRequired);
        Assert.False(created.ClinicalCouchRequired);
        Assert.Equal("Wheelchair accessible room please.", created.AdditionalRequirements);
        Assert.Null(created.ReviewedByName);
    }

    [Fact]
    public async Task Audit_timestamps_are_returned_as_UTC_and_booking_times_as_UK_local()
    {
        var client = await Requester();
        var body = ValidBody(await PathForAsync(factory, "Juniper House"));

        var response = await client.PostAsJsonAsync("/api/requests", body);
        var json = await response.Content.ReadAsStringAsync();

        // UTC audit fields end in "Z"; booking times are wall-clock times with no zone marker.
        Assert.Matches("\"createdAtUtc\":\"[^\"]+Z\"", json);
        Assert.Matches("\"termsAcceptedAtUtc\":\"[^\"]+Z\"", json);
        Assert.Contains($"\"startDateTime\":\"{body["startDateTime"]}\"", json);
    }

    [Fact]
    public async Task Requester_name_and_email_always_come_from_the_account_not_the_form()
    {
        var client = await Requester();
        var body = ValidBody(await PathForAsync(factory, "Juniper House"));
        body["requesterName"] = "Someone Else";
        body["requesterEmail"] = "someone.else@example.nhs.uk";

        var created = await CreateAsync(client, body);

        Assert.Equal("Riley Green", created.RequesterName);
        Assert.Equal(TestUsers.RequesterEmail, created.RequesterEmail);
    }

    [Fact]
    public async Task Empty_form_returns_an_error_for_every_required_field()
    {
        var client = await Requester();

        var response = await client.PostAsJsonAsync("/api/requests", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = (await response.Content.ReadFromJsonAsync<ValidationProblemDetails>())!;
        string[] required =
        [
            "CostCode", "BudgetHolderName", "BudgetHolderEmail", "RegionId", "SiteId", "BuildingId",
            "StartDateTime", "EndDateTime", "SinkRequired", "ClinicalCouchRequired", "AcceptTerms"
        ];
        Assert.All(required, field => Assert.Contains(field, problem.Errors.Keys));
        Assert.DoesNotContain("AdditionalRequirements", problem.Errors.Keys);   // optional
    }

    [Fact]
    public async Task Terms_must_be_accepted()
    {
        var problem = await PostExpecting400(b => b["acceptTerms"] = false);
        Assert.Equal("You must accept the terms and conditions.", Assert.Single(problem.Errors["AcceptTerms"]));
    }

    [Fact]
    public async Task End_must_be_after_start()
    {
        var problem = await PostExpecting400(b =>
        {
            b["startDateTime"] = FutureTime(30, 12);
            b["endDateTime"] = FutureTime(30, 9);
        });
        Assert.Contains("EndDateTime", problem.Errors.Keys);
    }

    [Fact]
    public async Task Start_cannot_be_in_the_past()
    {
        var problem = await PostExpecting400(b =>
        {
            b["startDateTime"] = FutureTime(-1, 9);
            b["endDateTime"] = FutureTime(-1, 12);
        });
        Assert.Contains("StartDateTime", problem.Errors.Keys);
    }

    [Theory]
    [InlineData("budgetHolderEmail", "not-an-email", "BudgetHolderEmail")]
    [InlineData("costCode", "bad code!", "CostCode")]
    public async Task Badly_formatted_fields_are_rejected(string field, string value, string errorKey)
    {
        var problem = await PostExpecting400(b => b[field] = value);
        Assert.Contains(errorKey, problem.Errors.Keys);
    }

    [Fact]
    public async Task Building_must_belong_to_the_selected_site_and_region()
    {
        var staffordshireBuilding = await PathForAsync(factory, "Alder House");

        // Redditch region/site selected, but a Staffordshire building id sent (e.g. tampered request).
        var problem = await PostExpecting400(b => b["buildingId"] = staffordshireBuilding.BuildingId);

        Assert.Contains("BuildingId", problem.Errors.Keys);
    }

    [Fact]
    public async Task Must_be_signed_in_to_create_a_request()
    {
        var body = ValidBody(await PathForAsync(factory, "Juniper House"));

        var response = await factory.CreateBrowserClient().PostAsJsonAsync("/api/requests", body);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Admins_cannot_create_requests_or_use_My_Requests()
    {
        var admin = await Admin();
        var body = ValidBody(await PathForAsync(factory, "Juniper House"));

        var create = await admin.PostAsJsonAsync("/api/requests", body);
        var mine = await admin.GetAsync("/api/requests/mine");

        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, mine.StatusCode);
    }

    [Fact]
    public async Task My_Requests_shows_only_my_own_requests_newest_first()
    {
        var riley = await Requester();
        var alex = await OtherRequester();

        var rileyFirst = await CreateAsync(riley);
        var alexRequest = await CreateAsync(alex);
        var rileySecond = await CreateAsync(riley);

        var mine = (await riley.GetFromJsonAsync<List<RequestSummaryResponse>>("/api/requests/mine"))!;
        var ids = mine.Select(r => r.Id).ToList();

        Assert.Contains(rileyFirst.Id, ids);
        Assert.Contains(rileySecond.Id, ids);
        Assert.DoesNotContain(alexRequest.Id, ids);
        Assert.True(ids.IndexOf(rileySecond.Id) < ids.IndexOf(rileyFirst.Id), "Newest should be first");

        var row = mine.Single(r => r.Id == rileyFirst.Id);
        Assert.Equal("Submitted", row.Status);
        Assert.Equal("Juniper House", row.BuildingName);
    }

    [Fact]
    public async Task Requester_can_open_their_own_request()
    {
        var client = await Requester();
        var created = await CreateAsync(client);

        var details = await client.GetFromJsonAsync<RequestDetailsResponse>($"/api/requests/{created.Id}");

        Assert.Equal(created.Id, details!.Id);
        Assert.Equal("ABC-123", details.CostCode);
    }

    [Fact]
    public async Task Requester_cannot_open_someone_elses_request()
    {
        var alexRequest = await CreateAsync(await OtherRequester());
        var riley = await Requester();

        var response = await riley.GetAsync($"/api/requests/{alexRequest.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);   // 404 hides that it exists
    }

    [Fact]
    public async Task Admin_can_open_any_request()
    {
        var created = await CreateAsync(await Requester());
        var admin = await Admin();

        var details = await admin.GetFromJsonAsync<RequestDetailsResponse>($"/api/requests/{created.Id}");

        Assert.Equal("Riley Green", details!.RequesterName);
    }

    [Fact]
    public async Task Unknown_request_returns_404()
    {
        var client = await Requester();

        var response = await client.GetAsync("/api/requests/99999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
