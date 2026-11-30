namespace ClinicSpace.Api.Models;

public class Site
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int RegionId { get; set; }
    public Region Region { get; set; } = null!;

    public List<Building> Buildings { get; set; } = [];
}
