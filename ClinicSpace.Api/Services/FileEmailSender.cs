using System.Text;
using Microsoft.Extensions.Options;

namespace ClinicSpace.Api.Services;

/// <summary>Development sender: saves each email as a .eml file instead of sending it.</summary>
public class FileEmailSender(
    IOptions<EmailSettings> options,
    IWebHostEnvironment environment,
    ILogger<FileEmailSender> logger) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        var folder = Path.Combine(environment.ContentRootPath, settings.FileFolder);
        Directory.CreateDirectory(folder);

        // e.g. 20261125-170512_CSR-000001-accepted.eml
        var safeSubject = string.Concat(message.Subject.Split(Path.GetInvalidFileNameChars()))
            .Replace(' ', '-');
        var fileName = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}_{safeSubject}.eml";
        var path = Path.Combine(folder, fileName);

        var eml = new StringBuilder()
            .AppendLine($"From: {settings.FromName} <{settings.FromAddress}>")
            .AppendLine($"To: {message.ToName} <{message.ToAddress}>")
            .AppendLine($"Subject: {message.Subject}")
            .AppendLine($"Date: {DateTime.UtcNow:R}")
            .AppendLine("MIME-Version: 1.0")
            .AppendLine("Content-Type: text/plain; charset=utf-8")
            .AppendLine()
            .Append(message.Body)
            .ToString();

        await File.WriteAllTextAsync(path, eml, cancellationToken);

        logger.LogInformation("Email \"{Subject}\" saved to {Path}", message.Subject, path);
    }
}
