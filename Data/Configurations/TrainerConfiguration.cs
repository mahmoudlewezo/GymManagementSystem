
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        // Primary Key
        builder.HasKey(t => t.Id);

        // Name
        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

        // Email
        builder.Property(t => t.Email)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("varchar(100)");

        builder.HasIndex(t => t.Email)
            .IsUnique();

        // Phone
        builder.Property(t => t.Phone)
            .IsRequired()
            .HasMaxLength(11)
            .HasColumnType("varchar(11)");

        builder.HasIndex(t => t.Phone)
            .IsUnique();

        // Egyptian Phone Prefix Validation
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Trainer_Phone",
            "[Phone] LIKE '010%' OR [Phone] LIKE '011%' OR [Phone] LIKE '012%' OR [Phone] LIKE '015%'"
        ));

        // Hire Date
        builder.Property(t => t.HireDate)
            .HasDefaultValueSql("GETDATE()");

        // Speciality
        builder.Property(t => t.Speciality)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("varchar(100)");

        // Address
        builder.OwnsOne(t => t.Address, address =>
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

        // One Trainer has Many Sessions
        builder.HasMany(t => t.Sessions)
            .WithOne(s => s.Trainer)
            .HasForeignKey(s => s.TrainerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
