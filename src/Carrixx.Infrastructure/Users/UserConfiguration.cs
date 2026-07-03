using Carrixx.Domain.Enums;
using Carrixx.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.Users;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.FirstName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(u => u.LastName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(u => u.ProfilePictureUrl)
            .HasMaxLength(500);

        builder.Property(u => u.RefreshToken)
            .HasMaxLength(500);

        builder.Ignore(u => u.FullName);
        builder.Ignore(u => u.DomainEvents);

        builder.Property(u => u.Role)
            .HasConversion(
                role => role.Name,
                value => UserRole.FromName(value))
            .HasMaxLength(50);

        builder.HasMany(u => u.Sales)
            .WithOne(s => s.SalesPerson)
            .HasForeignKey(s => s.SalesPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Inquiries)
            .WithOne(i => i.Customer)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}