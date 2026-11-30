using System.Net;
using System.Net.Http.Json;
using ClinicSpace.Api.Data;
using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Models;
using ClinicSpace.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static ClinicSpace.Api.Tests.Requests.RequestTestData;

namespace ClinicSpace.Api.Tests.Requests;

[Collection(ApiCollection.Name)]
public class AdminRequestTests(ClinicSpaceApiFactory factory)
{
    private Task<HttpClient> Requester() =>
        factory.CreateSignedInClientAsync(TestUsers.RequesterEmail, TestUsers.RequesterPassword);

    private Task<HttpClient> Admin() =>
        factory.CreateSignedInClientAsync(TestUsers.AdminEmail, TestUsers.AdminPassword);

    private async Task<RequestDetailsResponse> NewSubmittedRequestAsync()
    {
        var riley = await Requester();
        var response = await riley.PostAsJsonAsync("/api/requests", ValidBody(await PathForAsync(factory, "Juniper House")));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<RequestDetailsResponse>())!;
    }

    [Fact]
    public async Task Requesters_cannot_use_admin_endpoints()
    {
        var request = await NewSubmittedRequestAsync();
        var riley = await Requester();

        Assert.Equal(HttpStatusCode.Forbidden, (await riley.GetAsync("/api/admin/requests")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await riley.PostAsync($"/api/admin/requests/{request.Id}/accept", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await riley.PostAsync($"/api/admin/requests/{request.Id}/reject", null)).StatusCode);
    }

    [Fact]
    public async Task Admin_endpoints_require_sign_in()
    {
        var response = await factory.CreateBrowserClient().GetAsync("/api/admin/requests");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Admin_sees_requests_from_all_users_with_the_requesters_name()
    {
        var request = await NewSubmittedRequestAsync();
        var admin = await Admin();

        var all = await admin.GetFromJsonAsync<List<RequestSummaryResponse>>("/api/admin/requests");

        var row = Assert.Single(all!, r => r.Id == request.Id);
        Assert.Equal("Riley Green", row.RequesterName);
        Assert.Equal("Submitted", row.Status);
    }

    [Fact]
    public async Task Admin_can_filter_by_status()
    {
        var submitted = await NewSubmittedRequestAsync();
        var accepted = await NewSubmittedRequestAsync();
        var admin = await Admin();
        await admin.PostAsync($"/api/admin/requests/{accepted.Id}/accept", null);

        var onlySubmitted = await admin.GetFromJsonAsync<List<RequestSummaryResponse>>("/api/admin/requests?status=submitted");

        Assert.All(onlySubmitted!, r => Assert.Equal("Submitted", r.Status));
        Assert.Contains(onlySubmitted!, r => r.Id == submitted.Id);
        Assert.DoesNotContain(onlySubmitted!, r => r.Id == accepted.Id);
    }

    [Fact]
    public async Task Unknown_status_filter_returns_400()
    {
        var admin = await Admin();

        var response = await admin.GetAsync("/api/admin/requests?status=Maybe");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("accept", "Accepted")]
    [InlineData("reject", "Rejected")]
    public async Task Deciding_updates_the_status_records_the_admin_and_shows_in_My_Requests(string action, string expectedStatus)
    {
        var request = await NewSubmittedRequestAsync();
        var admin = await Admin();

        var response = await admin.PostAsync($"/api/admin/requests/{request.Id}/{action}", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var decided = (await response.Content.ReadFromJsonAsync<RequestDetailsResponse>())!;
        Assert.Equal(expectedStatus, decided.Status);
        Assert.Equal("Pat Jones", decided.ReviewedByName);
        Assert.NotNull(decided.ReviewedAtUtc);

        // The requester sees the new status in My Requests.
        var riley = await Requester();
        var mine = await riley.GetFromJsonAsync<List<RequestSummaryResponse>>("/api/requests/mine");
        Assert.Equal(expectedStatus, mine!.Single(r => r.Id == request.Id).Status);
    }

    [Theory]
    [InlineData("accept", "accepted")]
    [InlineData("reject", "rejected")]
    public async Task Deciding_emails_the_requester(string action, string word)
    {
        var request = await NewSubmittedRequestAsync();
        var admin = await Admin();

        await admin.PostAsync($"/api/admin/requests/{request.Id}/{action}", null);

        var email = Assert.Single(factory.Emails.SentWithSubjectStarting(request.Reference));
        Assert.Equal(TestUsers.RequesterEmail, email.ToAddress);
        Assert.Equal("Riley Green", email.ToName);
        Assert.Equal($"{request.Reference} {word}", email.Subject);
        Assert.Contains($"has been {word.ToUpperInvariant()}", email.Body);
        Assert.Contains("Juniper House", email.Body);
        Assert.Contains("Pat Jones", email.Body);
    }

    [Fact]
    public async Task A_decided_request_cannot_be_decided_again()
    {
        var request = await NewSubmittedRequestAsync();
        var admin = await Admin();
        await admin.PostAsync($"/api/admin/requests/{request.Id}/accept", null);

        var second = await admin.PostAsync($"/api/admin/requests/{request.Id}/reject", null);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var problem = await second.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Request already decided", problem!.Title);

        // Still Accepted, and only one email was sent.
        var details = await admin.GetFromJsonAsync<RequestDetailsResponse>($"/api/requests/{request.Id}");
        Assert.Equal("Accepted", details!.Status);
        Assert.Single(factory.Emails.SentWithSubjectStarting(request.Reference));
    }

    [Fact]
    public async Task Deciding_an_unknown_request_returns_404()
    {
        var admin = await Admin();

        var response = await admin.PostAsync("/api/admin/requests/99999999/accept", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task A_failed_email_does_not_undo_the_decision()
    {
        var request = await NewSubmittedRequestAsync();
        var admin = await Admin();
        factory.Emails.FailNextSend = true;

        var response = await admin.PostAsync($"/api/admin/requests/{request.Id}/accept", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var details = await admin.GetFromJsonAsync<RequestDetailsResponse>($"/api/requests/{request.Id}");
        Assert.Equal("Accepted", details!.Status);
    }

    [Fact]
    public async Task RowVersion_stops_a_stale_update_overwriting_a_newer_decision()
    {
        var request = await NewSubmittedRequestAsync();

        // Admin A loads the request...
        await using var scopeA = factory.Services.CreateAsyncScope();
        var dbA = scopeA.ServiceProvider.GetRequiredService<AppDbContext>();
        var staleCopy = await dbA.ClinicalSpaceRequests.SingleAsync(r => r.Id == request.Id);

        // ...meanwhile Admin B accepts it.
        var adminB = await Admin();
        (await adminB.PostAsync($"/api/admin/requests/{request.Id}/accept", null)).EnsureSuccessStatusCode();

        // Admin A now tries to save a rejection based on the old copy: SQL Server refuses it.
        staleCopy.Status = RequestStatus.Rejected;
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => dbA.SaveChangesAsync());
    }
}
