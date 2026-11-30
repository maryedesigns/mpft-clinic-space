using System.Net;
using System.Net.Http.Json;
using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Api.Tests.Identity;

[Collection(ApiCollection.Name)]
public class AuthTests(ClinicSpaceApiFactory factory)
{
    [Fact]
    public async Task Valid_login_returns_the_user_and_a_secure_cookie()
    {
        var client = factory.CreateBrowserClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = TestUsers.RequesterEmail, password = TestUsers.RequesterPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var user = await response.Content.ReadFromJsonAsync<CurrentUserResponse>();
        Assert.NotNull(user);
        Assert.Equal("Riley Green", user.FullName);
        Assert.Equal(TestUsers.RequesterEmail, user.Email);
        Assert.Equal("Requester", user.Role);

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("ClinicSpace.Auth=", cookie);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Response_never_contains_the_password_hash()
    {
        var client = factory.CreateBrowserClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = TestUsers.AdminEmail, password = TestUsers.AdminPassword });
        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("passwordHash", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("AQAAAA", body);   // prefix of every stored hash
    }

    [Fact]
    public async Task Email_is_not_case_sensitive()
    {
        var client = factory.CreateBrowserClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "  Pat.Jones@Example.NHS.uk ", password = TestUsers.AdminPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<CurrentUserResponse>();
        Assert.Equal("Admin", user!.Role);
    }

    [Theory]
    [InlineData(TestUsers.RequesterEmail, "wrong-password")]
    [InlineData("nobody@example.nhs.uk", "Password123!")]
    public async Task Wrong_password_and_unknown_email_get_the_same_generic_401(string email, string password)
    {
        var client = factory.CreateBrowserClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("The email address or password is incorrect.", problem!.Detail);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Missing_fields_return_400_with_field_errors()
    {
        var client = factory.CreateBrowserClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "not-an-email", password = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Email", problem!.Errors.Keys);
        Assert.Contains("Password", problem.Errors.Keys);
    }

    [Fact]
    public async Task Me_returns_401_when_not_signed_in()
    {
        var client = factory.CreateBrowserClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);   // 401, not a redirect
    }

    [Fact]
    public async Task Me_returns_the_signed_in_user()
    {
        var client = await factory.CreateSignedInClientAsync(TestUsers.AdminEmail, TestUsers.AdminPassword);

        var me = await client.GetFromJsonAsync<CurrentUserResponse>("/api/auth/me");

        Assert.Equal("Pat Jones", me!.FullName);
        Assert.Equal("Admin", me.Role);
    }

    [Fact]
    public async Task Logout_ends_the_session()
    {
        var client = await factory.CreateSignedInClientAsync(TestUsers.RequesterEmail, TestUsers.RequesterPassword);

        var logout = await client.PostAsync("/api/auth/logout", null);
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }
}
