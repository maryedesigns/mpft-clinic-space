using ClinicSpace.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Api.Data.Configurations;

public class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.ToTable("Buildings");
        builder.Property(b => b.Name).HasMaxLength(150).IsRequired();

        builder.HasOne(b => b.Site)
            .WithMany(s => s.Buildings)
            .HasForeignKey(b => b.SiteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => new { b.SiteId, b.Name }).IsUnique();
    }
}
