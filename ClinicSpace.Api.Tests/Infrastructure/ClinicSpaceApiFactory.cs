using System.Net.Http.Json;
using ClinicSpace.Api.Data;
using ClinicSpace.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ClinicSpace.Api.Tests.Infrastructure;

/// <summary>
/// Starts the API in memory against a separate test database (MpftClinicSpace_Tests) on the same
/// SQL Server as the app. The test database is dropped and rebuilt once per test run.
/// </summary>
public class ClinicSpaceApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string DefaultConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=MpftClinicSpace;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    public static readonly string TestConnectionString = BuildTestConnectionString();

    private static string BuildTestConnectionString()
    {
        // Same sources the app uses on a developer machine: user-secrets, then environment variables.
        var configured = new ConfigurationBuilder()
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build()
            .GetConnectionString("ClinicSpace");

        return new SqlConnectionStringBuilder(configured ?? DefaultConnectionString)
        {
            InitialCatalog = "MpftClinicSpace_Tests"
        }.ConnectionString;
    }

    /// <summary>Every email the app "sends" during the tests ends up here.</summary>
    public TestEmailSender Emails { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:ClinicSpace", TestConnectionString);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(Emails);
        });
    }

    // https so the Secure sign-in cookie is sent back, as in production.
    public HttpClient CreateBrowserClient() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        HandleCookies = true,
        AllowAutoRedirect = false
    });

    public async Task<HttpClient> CreateSignedInClientAsync(string email, string password)
    {
        var client = CreateBrowserClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();
        return client;
    }

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(TestConnectionString).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureDeletedAsync();

        // Touching Services starts the app, which migrates and seeds the database.
        _ = Services;
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;
}
