namespace ClinicSpace.Api.Services;

public enum DecisionOutcome
{
    Done,
    NotFound,
    AlreadyDecided   // it was already Accepted/Rejected (possibly by another admin a moment ago)
}
