using ClinicSpace.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Api.Data.Configurations;

public class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.ToTable("Sites");
        builder.Property(s => s.Name).HasMaxLength(150).IsRequired();

        builder.HasOne(s => s.Region)
            .WithMany(r => r.Sites)
            .HasForeignKey(s => s.RegionId)
            .OnDelete(DeleteBehavior.Restrict);   // never cascade-delete reference data

        builder.HasIndex(s => new { s.RegionId, s.Name }).IsUnique();
    }
}
