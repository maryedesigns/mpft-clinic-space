using ClinicSpace.Api.Data;
using ClinicSpace.Api.Data.Seed;
using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Models;
using ClinicSpace.Api.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ClinicSpace")
    ?? throw new InvalidOperationException("Connection string 'ClinicSpace' is not configured.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<RequestService>();
builder.Services.AddScoped<DatabaseSeeder>();

// "Email:Mode": "File" (default) saves emails as .eml files; "Smtp" sends them to a mail server.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<NotificationService>();
if (builder.Configuration["Email:Mode"]?.Equals("Smtp", StringComparison.OrdinalIgnoreCase) == true)
    builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
else
    builder.Services.AddScoped<IEmailSender, FileEmailSender>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "ClinicSpace.Auth";
        options.Cookie.HttpOnly = true;                          // not readable by JavaScript (XSS)
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;           // not sent by other websites (CSRF)
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;

        // This is an API, so reply 401 / 403 instead of redirecting to a login page.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// Secure by default: every endpoint needs a signed-in user unless marked [AllowAnonymous].
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

var app = builder.Build();

// Development only: apply migrations and load the seed data so the app runs with a single "dotnet run".
// In production, migrations would be a controlled release step and users would come from Microsoft Entra.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync(Path.Combine(AppContext.BaseDirectory, "csv-seed-data"));
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MPFT Clinic Space API");
        options.DocumentTitle = "MPFT Clinic Space API";
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();         // the built React app in wwwroot
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

// The React app is served from the same address as the API, so the SameSite=Strict cookie works without CORS.
// An unknown /api address gets a proper 404, not the React page.
app.MapFallback("/api/{**path}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found"));

// Any other address is a React page. AllowAnonymous so the sign-in page can load;
// the data behind every page is still protected by the /api endpoints.
app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();

// Lets the test project start this app in memory.
public partial class Program;
