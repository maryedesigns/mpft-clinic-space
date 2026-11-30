using System.Text;
using ClinicSpace.Api.Dtos;

namespace ClinicSpace.Api.Services;

public class NotificationService(IEmailSender emailSender)
{
    public Task SendDecisionEmailAsync(RequestDetailsResponse request, CancellationToken cancellationToken = default)
    {
        var decision = request.Status.ToLowerInvariant();   // "accepted" or "rejected"

        var body = new StringBuilder()
            .AppendLine($"Dear {request.RequesterName},")
            .AppendLine()
            .AppendLine($"Your clinical space request {request.Reference} has been {decision.ToUpperInvariant()}.")
            .AppendLine()
            .AppendLine("Request details")
            .AppendLine("---------------")
            .AppendLine($"Location:        {request.BuildingName}, {request.SiteName}, {request.RegionName}")
            .AppendLine($"From:            {request.StartDateTime:dddd d MMMM yyyy, HH:mm}")
            .AppendLine($"To:              {request.EndDateTime:dddd d MMMM yyyy, HH:mm}")
            .AppendLine($"Sink:            {(request.SinkRequired ? "Yes" : "No")}")
            .AppendLine($"Clinical couch:  {(request.ClinicalCouchRequired ? "Yes" : "No")}")
            .AppendLine($"Cost code:       {request.CostCode}")
            .AppendLine()
            .AppendLine($"Decided by {request.ReviewedByName}.")
            .AppendLine("You can see the current status of all your requests in My Requests.")
            .AppendLine()
            .AppendLine("This is an automated message from MPFT Clinic Space. Please do not reply.")
            .ToString();

        var message = new EmailMessage(
            ToAddress: request.RequesterEmail,
            ToName: request.RequesterName,
            Subject: $"{request.Reference} {decision}",
            Body: body);

        return emailSender.SendAsync(message, cancellationToken);
    }
}
