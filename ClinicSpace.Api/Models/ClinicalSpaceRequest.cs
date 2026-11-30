using ClinicSpace.Api.Helpers;

namespace ClinicSpace.Api.Models;

public class ClinicalSpaceRequest : IAuditable
{
    public int Id { get; set; }

    // Name and email are not copied here: they are read from the User record.
    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;

    public required string CostCode { get; set; }
    public required string BudgetHolderName { get; set; }
    public required string BudgetHolderEmail { get; set; }

    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;

    // UK local wall-clock times (Europe/London): a booking for 09:00 means 09:00 at the site.
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    public bool SinkRequired { get; set; }
    public bool ClinicalCouchRequired { get; set; }
    public string? AdditionalRequirements { get; set; }

    /// <summary>When the requester accepted the Terms and Conditions (evidence, not just a yes/no).</summary>
    public DateTime TermsAcceptedAtUtc { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Submitted;

    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    /// <summary>
    /// SQL Server rowversion. Stops two admins from deciding the same request at the
    /// same time: the second save fails instead of silently overwriting the first.
    /// </summary>
    public byte[] RowVersion { get; set; } = [];
}
