using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService, ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await authService.ValidateCredentialsAsync(request.Email, request.Password, cancellationToken);

        if (user is null)
        {
            // Same message whether the email or the password was wrong,
            // so nobody can use this page to find out which emails have accounts.
            logger.LogWarning("Failed sign-in attempt");
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Sign-in failed",
                detail: "The email address or password is incorrect.");
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            AuthService.CreatePrincipal(user, CookieAuthenticationDefaults.AuthenticationScheme));

        logger.LogInformation("User {UserId} signed in as {Role}", user.Id, user.Role);
        return Ok(CurrentUserResponse.From(user));
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var user = await authService.FindByIdAsync(User.GetUserId(), cancellationToken);

        if (user is null)
        {
            // The account has been removed since they signed in: end the session.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Unauthorized();
        }

        return Ok(CurrentUserResponse.From(user));
    }
}
