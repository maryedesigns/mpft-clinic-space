using ClinicSpace.Api.Dtos;

namespace ClinicSpace.Api.Services;

public record CreateRequestResult(RequestDetailsResponse? Request, Dictionary<string, string> Errors)
{
    public bool Succeeded => Errors.Count == 0;
}
