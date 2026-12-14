
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations;

public class MemberPlanConfiguration : IEntityTypeConfiguration<MemberPlan>
{
    public void Configure(EntityTypeBuilder<MemberPlan> builder)
    {
        builder.HasKey(mp => mp.Id);

        builder.Property(mp => mp.StartDate)
            .HasDefaultValueSql("GETDATE()")
            .IsRequired();

        builder.Property(mp => mp.EndDate)
            .IsRequired();

        // Member -> Many Memberships
        builder.HasOne(mp => mp.Member)
            .WithMany(m => m.Memberships)
            .HasForeignKey(mp => mp.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        // Plan -> Many Memberships
        builder.HasOne(mp => mp.Plan)
            .WithMany(p => p.Memberships)
            .HasForeignKey(mp => mp.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(mp => mp.MemberId);
        builder.HasIndex(mp => mp.PlanId);

        // Status is calculated in C# and is not stored in the database.
        builder.Ignore(mp => mp.Status);
    }
}
