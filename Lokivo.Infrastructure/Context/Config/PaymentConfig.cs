using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class PaymentConfig : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasOne(p => p.Organization)
                .WithMany()
                .HasForeignKey(p => p.OrganizationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.Lease)
                .WithMany()
                .HasForeignKey(p => p.LeaseId)
                .IsRequired();

            builder.Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.PaymentCategory)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(p => p.PaymentStatus)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(p => p.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.PaidAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.BillingMonth)
                .IsRequired();

            builder.Property(p => p.BillingYear)
                .IsRequired();

            builder.Property(p => p.Notes)
                .HasMaxLength(500);
        }
    }
}
