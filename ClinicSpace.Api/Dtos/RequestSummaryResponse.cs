using ClinicSpace.Api.Helpers;
using ClinicSpace.Api.Models;

namespace ClinicSpace.Api.Dtos;

public record RequestSummaryResponse(
    int Id,
    string Reference,
    string RequesterName,
    string RegionName,
    string SiteName,
    string BuildingName,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string Status,
    DateTime CreatedAtUtc)
{
    public static RequestSummaryResponse From(ClinicalSpaceRequest r) => new(
        r.Id,
        RequestReference.For(r.Id),
        r.Requester.FullName,
        r.Building.Site.Region.Name,
        r.Building.Site.Name,
        r.Building.Name,
        r.StartDateTime,
        r.EndDateTime,
        r.Status.ToString(),
        r.CreatedAtUtc);
}
