using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace ClinicSpace.Api.Services;

/// <summary>For local testing, point it at a test inbox such as smtp4dev (see README).</summary>
public class SmtpEmailSender(IOptions<EmailSettings> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;

        using var mail = new MailMessage
        {
            From = new MailAddress(settings.FromAddress, settings.FromName),
            Subject = message.Subject,
            Body = message.Body,
            IsBodyHtml = false
        };
        mail.To.Add(new MailAddress(message.ToAddress, message.ToName));

        using var client = new SmtpClient(settings.SmtpHost, settings.SmtpPort)
        {
            EnableSsl = settings.SmtpEnableSsl
        };
        if (!string.IsNullOrEmpty(settings.SmtpUserName))
            client.Credentials = new NetworkCredential(settings.SmtpUserName, settings.SmtpPassword);

        await client.SendMailAsync(mail, cancellationToken);

        logger.LogInformation("Email \"{Subject}\" sent via SMTP {Host}:{Port}",
            message.Subject, settings.SmtpHost, settings.SmtpPort);
    }
}
