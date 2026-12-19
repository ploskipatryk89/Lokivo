using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class LeaseConfig : IEntityTypeConfiguration<Lease>
    {
        public void Configure(EntityTypeBuilder<Lease> builder)
        {
            builder.ToTable("Leases");

            builder.HasOne(l => l.Organization)
                .WithMany(o => o.Leases)
                .HasForeignKey(l => l.OrganizationId)
                .IsRequired();

            builder.HasOne(l => l.Property)
                .WithMany(p => p.Leases)
                .HasForeignKey(l => l.PropertyId)
                .OnDelete(DeleteBehavior.NoAction);
            

            builder.Property(l => l.ContractNumber)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(l => l.ContractNumber)
                .IsUnique();

            builder.Property(l => l.LeaseStatus)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(l => l.StartDate)
                .IsRequired();

            builder.Property(l => l.RentAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(l => l.AdminFeeAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(l => l.UtilitiesAdvanceAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(l => l.PaymentDayOfMonth)
                .IsRequired();

            builder.Property(l => l.IsDepositPaid)
                .IsRequired();

            builder.Property(l => l.DepositAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(l => l.Notes)
                 .HasMaxLength(500);
        }
    }
}
