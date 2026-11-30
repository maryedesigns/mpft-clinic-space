using System.Collections.Concurrent;
using ClinicSpace.Api.Services;

namespace ClinicSpace.Api.Tests.Infrastructure;

/// <summary>Keeps every "sent" email in memory so tests can check them.</summary>
public class TestEmailSender : IEmailSender
{
    public ConcurrentQueue<EmailMessage> Sent { get; } = new();

    /// <summary>Set to true to make the next send fail (to test that a failed email doesn't undo a decision).</summary>
    public bool FailNextSend { get; set; }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        if (FailNextSend)
        {
            FailNextSend = false;
            throw new InvalidOperationException("Simulated mail server failure.");
        }

        Sent.Enqueue(message);
        return Task.CompletedTask;
    }

    public List<EmailMessage> SentWithSubjectStarting(string reference) =>
        Sent.Where(m => m.Subject.StartsWith(reference, StringComparison.Ordinal)).ToList();
}
