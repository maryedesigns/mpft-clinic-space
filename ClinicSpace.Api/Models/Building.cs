namespace ClinicSpace.Api.Models;

/// <summary>
/// A building belongs to exactly one site. Requests reference a building only;
/// the site and region are derived through this relationship rather than duplicated.
/// </summary>
public class Building
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;
}
