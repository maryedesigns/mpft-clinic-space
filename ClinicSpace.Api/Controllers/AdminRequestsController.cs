using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Models;
using ClinicSpace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Api.Controllers;

// Admins open a single request through GET /api/requests/{id}.
[ApiController]
[Route("api/admin/requests")]
[Authorize(Roles = Roles.Admin)]
public class AdminRequestsController(RequestService requests) : ControllerBase
{
    /// <summary>status: Submitted, Accepted or Rejected (optional). sort: newest (default), oldest or start.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(string? status, string? sort, CancellationToken cancellationToken)
    {
        RequestStatus? statusFilter = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<RequestStatus>(status, ignoreCase: true, out var parsed))
            {
                ModelState.AddModelError("status", "Status must be Submitted, Accepted or Rejected.");
                return ValidationProblem(ModelState);
            }
            statusFilter = parsed;
        }

        var allRequests = await requests.GetAllAsync(statusFilter, sort, cancellationToken);
        return Ok(allRequests);
    }

    [HttpPost("{id:int}/accept")]
    public Task<IActionResult> Accept(int id, CancellationToken cancellationToken) =>
        Decide(id, RequestStatus.Accepted, cancellationToken);

    [HttpPost("{id:int}/reject")]
    public Task<IActionResult> Reject(int id, CancellationToken cancellationToken) =>
        Decide(id, RequestStatus.Rejected, cancellationToken);

    private async Task<IActionResult> Decide(int id, RequestStatus decision, CancellationToken cancellationToken)
    {
        var result = await requests.DecideAsync(id, User.GetUserId(), decision, cancellationToken);

        return result.Outcome switch
        {
            DecisionOutcome.Done => Ok(result.Request),

            DecisionOutcome.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Request not found"),

            _ => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Request already decided",
                detail: "This request has already been accepted or rejected. Refresh to see its current status.")
        };
    }
}
