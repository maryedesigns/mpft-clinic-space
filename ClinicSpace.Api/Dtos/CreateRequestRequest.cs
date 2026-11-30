using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Api.Dtos;

/// <summary>
/// Rules that need the database or the clock are checked in RequestService.
/// The requester's name and email are never accepted from the client: they come from the signed-in account.
/// </summary>
public record CreateRequestRequest
{
    [Required(ErrorMessage = "Enter a cost code.")]
    [RegularExpression("^[A-Za-z0-9-]{2,20}$",
        ErrorMessage = "Cost code must be 2 to 20 letters, numbers or hyphens.")]
    public string? CostCode { get; init; }

    [Required(ErrorMessage = "Enter the budget holder's name.")]
    [MaxLength(200, ErrorMessage = "Budget holder name must be 200 characters or fewer.")]
    public string? BudgetHolderName { get; init; }

    [Required(ErrorMessage = "Enter the budget holder's email address.")]
    [EmailAddress(ErrorMessage = "Enter the budget holder's email address in the correct format, like name@example.nhs.uk.")]
    [MaxLength(256, ErrorMessage = "Budget holder email must be 256 characters or fewer.")]
    public string? BudgetHolderEmail { get; init; }

    [Required(ErrorMessage = "Select a region.")]
    public int? RegionId { get; init; }

    [Required(ErrorMessage = "Select a site.")]
    public int? SiteId { get; init; }

    [Required(ErrorMessage = "Select a building.")]
    public int? BuildingId { get; init; }

    /// <summary>UK local time, e.g. "2026-12-01T09:00".</summary>
    [Required(ErrorMessage = "Enter the start date and time.")]
    public DateTime? StartDateTime { get; init; }

    /// <summary>UK local time, e.g. "2026-12-01T17:00".</summary>
    [Required(ErrorMessage = "Enter the end date and time.")]
    public DateTime? EndDateTime { get; init; }

    // Nullable so the user must actively choose Yes or No (no hidden default).
    [Required(ErrorMessage = "Select whether a sink is required.")]
    public bool? SinkRequired { get; init; }

    [Required(ErrorMessage = "Select whether a clinical couch is required.")]
    public bool? ClinicalCouchRequired { get; init; }

    [MaxLength(1000, ErrorMessage = "Additional requirements must be 1000 characters or fewer.")]
    public string? AdditionalRequirements { get; init; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms and conditions.")]
    public bool AcceptTerms { get; init; }
}
