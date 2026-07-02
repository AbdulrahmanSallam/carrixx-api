using Carrixx.Domain.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.Features;

internal sealed class VehicleFeatureConfiguration : IEntityTypeConfiguration<VehicleFeature>
{
    public void Configure(EntityTypeBuilder<VehicleFeature> builder)
    {
        builder.HasKey(vf => new { vf.VehicleId, vf.FeatureId });

        builder.Property(vf => vf.AdditionalInfo)
            .HasMaxLength(500);

        builder.HasOne(vf => vf.Vehicle)
            .WithMany(v => v.VehicleFeatures)
            .HasForeignKey(vf => vf.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(vf => vf.Feature)
            .WithMany(f => f.VehicleFeatures)
            .HasForeignKey(vf => vf.FeatureId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(vf => !vf.IsDeleted);
    }
}