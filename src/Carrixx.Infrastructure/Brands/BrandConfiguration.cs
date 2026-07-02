using Carrixx.Domain.Brands;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.Brands;

internal sealed class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.Property(b => b.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(b => b.Name)
            .IsUnique()
            .HasFilter("IsDeleted = 0");

        builder.Property(b => b.LogoUrl)
            .HasMaxLength(500);

        builder.Property(b => b.CountryOfOrigin)
            .HasMaxLength(100);

        builder.Property(b => b.Description)
            .HasMaxLength(1000);

        builder.HasMany(b => b.Models)
            .WithOne(m => m.Brand)
            .HasForeignKey(m => m.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.Vehicles)
            .WithOne(v => v.Brand)
            .HasForeignKey(v => v.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}