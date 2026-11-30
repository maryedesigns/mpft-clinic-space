using ClinicSpace.Api.Helpers;

namespace ClinicSpace.Api.Models;

public class User : IAuditable
{
    public int Id { get; set; }

    public required string FullName { get; set; }

    /// <summary>The sign-in name. Stored lower-case and unique.</summary>
    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public UserRole Role { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
