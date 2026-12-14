
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        // Primary Key
        builder.HasKey(m => m.Id);

        // Name
        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

        // Email
        builder.Property(m => m.Email)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("varchar(100)");

        builder.HasIndex(m => m.Email)
            .IsUnique();

        // Phone
        builder.Property(m => m.Phone)
            .IsRequired()
            .HasMaxLength(11)
            .HasColumnType("varchar(11)");

        builder.HasIndex(m => m.Phone)
            .IsUnique();

        // Egyptian Phone Validation
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Member_Phone",
            "[Phone] LIKE '010%' OR [Phone] LIKE '011%' OR [Phone] LIKE '012%' OR [Phone] LIKE '015%'"
        ));

        // Date
        builder.Property(m => m.JoinDate)
            .HasDefaultValueSql("GETDATE()");

        // Photo
        builder.Property(m => m.Photo)
            .HasMaxLength(500);

        // Address (Owned Entity)
        builder.OwnsOne(m => m.Address, address =>
        {
            address.Property(a => a.BuildingNumber)
                .IsRequired()
                .HasMaxLength(10)
                .HasColumnName("BuildingNumber");

            address.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Street");

            address.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("City");
        });

        // Ignore Computed Properties if any
    }
}
