using ClinicSpace.Api.Data;
using ClinicSpace.Api.Dtos;
using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Api.Services;

public class RequestService(
    AppDbContext db,
    LocationService locations,
    NotificationService notifications,
    ILogger<RequestService> logger)
{
    public async Task<CreateRequestResult> CreateAsync(int requesterId, CreateRequestRequest input, CancellationToken cancellationToken = default)
    {
        // Field rules are checked by the attributes on CreateRequestRequest; these rules need the clock or the database.
        var errors = new Dictionary<string, string>();

        var start = input.StartDateTime!.Value;
        var end = input.EndDateTime!.Value;

        if (start < UkTime.Now())
            errors["StartDateTime"] = "Start date and time must be in the future.";

        if (end <= start)
            errors["EndDateTime"] = "End date and time must be after the start date and time.";

        var locationIsValid = await locations.IsValidSelectionAsync(
            input.RegionId!.Value, input.SiteId!.Value, input.BuildingId!.Value, cancellationToken);
        if (!locationIsValid)
            errors["BuildingId"] = "Select a building from the chosen site and region.";

        if (errors.Count > 0)
            return new CreateRequestResult(null, errors);

        var request = new ClinicalSpaceRequest
        {
            RequesterId = requesterId,                 // always the signed-in user, never from the form
            CostCode = input.CostCode!.Trim().ToUpperInvariant(),
            BudgetHolderName = input.BudgetHolderName!.Trim(),
            BudgetHolderEmail = input.BudgetHolderEmail!.Trim().ToLowerInvariant(),
            BuildingId = input.BuildingId!.Value,
            StartDateTime = start,
            EndDateTime = end,
            SinkRequired = input.SinkRequired!.Value,
            ClinicalCouchRequired = input.ClinicalCouchRequired!.Value,
            AdditionalRequirements = string.IsNullOrWhiteSpace(input.AdditionalRequirements)
                ? null
                : input.AdditionalRequirements.Trim(),
            TermsAcceptedAtUtc = DateTime.UtcNow,
            Status = RequestStatus.Submitted
        };

        db.ClinicalSpaceRequests.Add(request);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Request {Reference} submitted by user {UserId}", RequestReference.For(request.Id), requesterId);

        var saved = await RequestsWithRelatedData().SingleAsync(r => r.Id == request.Id, cancellationToken);
        return new CreateRequestResult(RequestDetailsResponse.From(saved), errors);
    }

    public async Task<List<RequestSummaryResponse>> GetMineAsync(int requesterId, CancellationToken cancellationToken = default)
    {
        var requests = await RequestsWithRelatedData()
            .Where(r => r.RequesterId == requesterId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return requests.Select(RequestSummaryResponse.From).ToList();
    }

    /// <summary>
    /// Returns null both when the request doesn't exist and when the user may not see it,
    /// so a requester can't find out that someone else's request exists.
    /// </summary>
    public async Task<RequestDetailsResponse?> GetDetailsAsync(int requestId, int userId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var request = await RequestsWithRelatedData()
            .SingleOrDefaultAsync(r => r.Id == requestId && (isAdmin || r.RequesterId == userId), cancellationToken);

        return request is null ? null : RequestDetailsResponse.From(request);
    }

    public async Task<List<RequestSummaryResponse>> GetAllAsync(RequestStatus? status, string? sort, CancellationToken cancellationToken = default)
    {
        var query = RequestsWithRelatedData();

        if (status is not null)
            query = query.Where(r => r.Status == status);

        query = sort?.ToLowerInvariant() switch
        {
            "oldest" => query.OrderBy(r => r.CreatedAtUtc),
            "start" => query.OrderBy(r => r.StartDateTime),
            _ => query.OrderByDescending(r => r.CreatedAtUtc)
        };

        var requests = await query.ToListAsync(cancellationToken);
        return requests.Select(RequestSummaryResponse.From).ToList();
    }

    /// <summary>Only a Submitted request can be decided: a decision is final.</summary>
    public async Task<DecisionResult> DecideAsync(int requestId, int adminId, RequestStatus decision, CancellationToken cancellationToken = default)
    {
        var request = await db.ClinicalSpaceRequests.SingleOrDefaultAsync(r => r.Id == requestId, cancellationToken);

        if (request is null)
            return new DecisionResult(DecisionOutcome.NotFound);

        if (request.Status != RequestStatus.Submitted)
            return new DecisionResult(DecisionOutcome.AlreadyDecided);

        request.Status = decision;
        request.ReviewedById = adminId;
        request.ReviewedAtUtc = DateTime.UtcNow;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another admin decided this request between us loading and saving it.
            // RowVersion makes SQL Server refuse our save instead of overwriting theirs.
            return new DecisionResult(DecisionOutcome.AlreadyDecided);
        }

        logger.LogInformation("Request {Reference} {Decision} by user {AdminId}",
            RequestReference.For(requestId), decision, adminId);

        var details = RequestDetailsResponse.From(
            await RequestsWithRelatedData().SingleAsync(r => r.Id == requestId, cancellationToken));

        // The decision is already saved. If the email fails we log it, but don't undo the decision.
        try
        {
            await notifications.SendDecisionEmailAsync(details, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Decision email for {Reference} could not be sent", details.Reference);
        }

        return new DecisionResult(DecisionOutcome.Done, details);
    }

    private IQueryable<ClinicalSpaceRequest> RequestsWithRelatedData() =>
        db.ClinicalSpaceRequests
            .AsNoTracking()
            .Include(r => r.Requester)
            .Include(r => r.ReviewedBy)
            .Include(r => r.Building).ThenInclude(b => b.Site).ThenInclude(s => s.Region);
}
