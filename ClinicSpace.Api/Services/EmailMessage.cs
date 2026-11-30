namespace ClinicSpace.Api.Services;

public record EmailMessage(string ToAddress, string ToName, string Subject, string Body);
