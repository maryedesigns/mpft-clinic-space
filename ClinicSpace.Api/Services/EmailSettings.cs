namespace ClinicSpace.Api.Services;

public class EmailSettings
{
    /// <summary>"File" (default) writes emails to a folder; "Smtp" sends them to a mail server.</summary>
    public string Mode { get; set; } = "File";

    public string FromAddress { get; set; } = "no-reply@clinicspace.mpft.local";
    public string FromName { get; set; } = "MPFT Clinic Space";

    /// <summary>Folder for File mode (relative to the API project folder).</summary>
    public string FileFolder { get; set; } = "sent-emails";

    // SMTP mode
    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 25;
    public bool SmtpEnableSsl { get; set; }
    public string? SmtpUserName { get; set; }
    public string? SmtpPassword { get; set; }
}
