using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Models;

namespace ClinicSpace.Api.Dtos;

public record RequestDetailsResponse(
    int Id,
    string Reference,
    string Status,
    string RequesterName,
    string RequesterEmail,
    string CostCode,
    string BudgetHolderName,
    string BudgetHolderEmail,
    int RegionId,
    string RegionName,
    int SiteId,
    string SiteName,
    int BuildingId,
    string BuildingName,
    DateTime StartDateTime,
    DateTime EndDateTime,
    bool SinkRequired,
    bool ClinicalCouchRequired,
    string? AdditionalRequirements,
    DateTime TermsAcceptedAtUtc,
    string? ReviewedByName,
    DateTime? ReviewedAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc)
{
    public static RequestDetailsResponse From(ClinicalSpaceRequest r) => new(
        r.Id,
        RequestReference.For(r.Id),
        r.Status.ToString(),
        r.Requester.FullName,
        r.Requester.Email,
        r.CostCode,
        r.BudgetHolderName,
        r.BudgetHolderEmail,
        r.Building.Site.RegionId,
        r.Building.Site.Region.Name,
        r.Building.SiteId,
        r.Building.Site.Name,
        r.BuildingId,
        r.Building.Name,
        r.StartDateTime,
        r.EndDateTime,
        r.SinkRequired,
        r.ClinicalCouchRequired,
        r.AdditionalRequirements,
        r.TermsAcceptedAtUtc,
        r.ReviewedBy?.FullName,
        r.ReviewedAtUtc,
        r.CreatedAtUtc,
        r.UpdatedAtUtc);
}
