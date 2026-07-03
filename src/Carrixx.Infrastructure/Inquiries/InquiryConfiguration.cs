using Carrixx.Domain.Inquiries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carrixx.Infrastructure.Inquiries;

internal sealed class InquiryConfiguration : IEntityTypeConfiguration<Inquiry>
{
    public void Configure(EntityTypeBuilder<Inquiry> builder)
    {
        builder.Property(i => i.CustomerName)
            .HasMaxLength(100)
            .IsRequired();

        builder.OwnsOne(i => i.ContactInfo, contact =>
        {
            contact.Property(c => c.Email)
                .HasColumnName("Email")
                .HasMaxLength(256)
                .IsRequired();

            contact.Property(c => c.PhoneNumber)
                .HasColumnName("PhoneNumber")
                .HasMaxLength(20)
                .IsRequired();

            contact.Property(c => c.AlternatePhoneNumber)
                .HasColumnName("AlternatePhoneNumber")
                .HasMaxLength(20);
        });

        builder.Property(i => i.Message)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(i => i.Status)
            .HasConversion(
                status => status.Name,
                value => InquiryStatus.FromName(value))
            .HasMaxLength(50);

        builder.Property(i => i.Response)
            .HasMaxLength(2000);

        builder.HasOne(i => i.Vehicle)
            .WithMany(v => v.Inquiries)
            .HasForeignKey(i => i.VehicleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(i => i.Customer)
            .WithMany(u => u.Inquiries)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}