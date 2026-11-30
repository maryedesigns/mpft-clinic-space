namespace ClinicSpace.Api.Helpers;

/// <summary>Timestamps are set (in UTC) by AppDbContext.SaveChangesAsync.</summary>
public interface IAuditable
{
    DateTime CreatedAtUtc { get; set; }
    DateTime UpdatedAtUtc { get; set; }
}
