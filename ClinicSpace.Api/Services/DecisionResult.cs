using ClinicSpace.Api.Dtos;

namespace ClinicSpace.Api.Services;

public record DecisionResult(DecisionOutcome Outcome, RequestDetailsResponse? Request = null);
