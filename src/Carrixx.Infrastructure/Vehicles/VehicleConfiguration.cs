using Carrixx.Domain.Enums;
using Carrixx.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.Vehicles;

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.Property(v => v.VIN)
            .HasMaxLength(17)
            .IsRequired();

        builder.HasIndex(v => v.VIN)
            .IsUnique()
            .HasFilter("IsDeleted = 0");

        builder.Property(v => v.Color)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(v => v.Description)
            .HasMaxLength(2000);

        builder.OwnsOne(v => v.Price, price =>
        {
            price.Property(p => p.Amount)
                .HasColumnName("Price")
                .HasPrecision(18, 2)
                .IsRequired();

            price.Property(p => p.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(v => v.FuelType)
            .HasConversion(
                fuelType => fuelType.Name,
                value => FuelType.FromName(value))
            .HasMaxLength(50);

        builder.Property(v => v.Transmission)
            .HasConversion(
                transmission => transmission.Name,
                value => TransmissionType.FromName(value))
            .HasMaxLength(50);

        builder.Property(v => v.Status)
            .HasConversion(
                status => status.Name,
                value => VehicleStatus.FromName(value))
            .HasMaxLength(50);

        builder.HasOne(v => v.Brand)
            .WithMany(b => b.Vehicles)
            .HasForeignKey(v => v.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Model)
            .WithMany(m => m.Vehicles)
            .HasForeignKey(v => v.ModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Images)
            .WithOne(i => i.Vehicle)
            .HasForeignKey(i => i.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.VehicleFeatures)
            .WithOne(vf => vf.Vehicle)
            .HasForeignKey(vf => vf.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Sales)
            .WithOne(s => s.Vehicle)
            .HasForeignKey(s => s.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Inquiries)
            .WithOne(i => i.Vehicle)
            .HasForeignKey(i => i.VehicleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(v => v.TestDrives)
            .WithOne(td => td.Vehicle)
            .HasForeignKey(td => td.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(v => !v.IsDeleted);
    }
}