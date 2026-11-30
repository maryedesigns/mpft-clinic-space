using ClinicSpace.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Api.Data.Configurations;

public class ClinicalSpaceRequestConfiguration : IEntityTypeConfiguration<ClinicalSpaceRequest>
{
    public void Configure(EntityTypeBuilder<ClinicalSpaceRequest> builder)
    {
        builder.ToTable("ClinicalSpaceRequests", table =>
        {
            // Database-level safety net; the API also validates this before saving.
            table.HasCheckConstraint("CK_ClinicalSpaceRequests_EndAfterStart",
                "[EndDateTime] > [StartDateTime]");
        });

        builder.Property(r => r.CostCode).HasMaxLength(20).IsRequired();
        builder.Property(r => r.BudgetHolderName).HasMaxLength(200).IsRequired();
        builder.Property(r => r.BudgetHolderEmail).HasMaxLength(256).IsRequired();
        builder.Property(r => r.AdditionalRequirements).HasMaxLength(1000);

        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        builder.Property(r => r.RowVersion).IsRowVersion();

        // Restrict deletes: removing a user or building must never silently remove requests.
        builder.HasOne(r => r.Requester)
            .WithMany()
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ReviewedBy)
            .WithMany()
            .HasForeignKey(r => r.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Building)
            .WithMany()
            .HasForeignKey(r => r.BuildingId)
            .OnDelete(DeleteBehavior.Restrict);

        // Supports the two main queries: "my requests, newest first" and "admin list filtered by status".
        builder.HasIndex(r => new { r.RequesterId, r.CreatedAtUtc });
        builder.HasIndex(r => new { r.Status, r.CreatedAtUtc });
    }
}
