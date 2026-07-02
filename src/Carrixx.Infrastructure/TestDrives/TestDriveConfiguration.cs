using Carrixx.Domain.TestDrives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.TestDrives;

internal sealed class TestDriveConfiguration : IEntityTypeConfiguration<TestDrive>
{
    public void Configure(EntityTypeBuilder<TestDrive> builder)
    {
        builder.Property(td => td.Status)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(td => td.Notes)
            .HasMaxLength(500);

        builder.HasOne(td => td.Vehicle)
            .WithMany(v => v.TestDrives)
            .HasForeignKey(td => td.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(td => td.Customer)
            .WithMany()
            .HasForeignKey(td => td.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}