using Carrixx.Domain.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.Features;

internal sealed class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.Property(f => f.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(f => f.Name)
            .IsUnique()
            .HasFilter("IsDeleted = 0");

        builder.Property(f => f.Description)
            .HasMaxLength(500);

        builder.Property(f => f.Category)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasMany(f => f.VehicleFeatures)
            .WithOne(vf => vf.Feature)
            .HasForeignKey(vf => vf.FeatureId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(f => !f.IsDeleted);
    }
}