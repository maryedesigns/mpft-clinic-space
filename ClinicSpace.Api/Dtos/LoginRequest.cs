using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Api.Dtos;

public record LoginRequest
{
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter an email address in the correct format, like name@example.nhs.uk.")]
    [MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter your password.")]
    [MaxLength(200)]
    public string Password { get; init; } = string.Empty;
}
