using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Models;
using ClinicSpace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController(RequestService requests) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Roles.Requester)]
    public async Task<IActionResult> Create(CreateRequestRequest input, CancellationToken cancellationToken)
    {
        var result = await requests.CreateAsync(User.GetUserId(), input, cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var (field, message) in result.Errors)
                ModelState.AddModelError(field, message);

            return ValidationProblem(ModelState);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Request!.Id }, result.Request);
    }

    [HttpGet("mine")]
    [Authorize(Roles = Roles.Requester)]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var myRequests = await requests.GetMineAsync(User.GetUserId(), cancellationToken);
        return Ok(myRequests);
    }

    // Someone else's request returns 404, not 403, so its existence is not revealed.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var request = await requests.GetDetailsAsync(id, User.GetUserId(), User.IsAdmin(), cancellationToken);

        if (request is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Request not found");

        return Ok(request);
    }
}
