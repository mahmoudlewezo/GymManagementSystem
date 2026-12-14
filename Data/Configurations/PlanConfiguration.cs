
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.DurationDays)
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Plan_DurationDays",
            "[DurationDays] BETWEEN 1 AND 365"
        ));

        builder.Property(p => p.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        // A plan can have many memberships.
        // Restrict physical deletion to preserve membership history.
        builder.HasMany(p => p.Memberships)
            .WithOne(mp => mp.Plan)
            .HasForeignKey(mp => mp.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

