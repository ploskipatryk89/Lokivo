using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class LeaseTenantConfig : IEntityTypeConfiguration<LeaseTenant>
    {
        public void Configure(EntityTypeBuilder<LeaseTenant> builder)
        {
            builder.ToTable("LeaseTenants");

            builder.HasOne(l => l.Lease)
                .WithMany(l => l.LeaseTenants)
                .HasForeignKey(l => l.LeaseId)
                .IsRequired();

            builder.HasOne(l => l.Tenant)
                .WithMany(t => t.LeaseTenants)
                .HasForeignKey(l => l.TenantId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(l => new { l.LeaseId, l.TenantId })
                .IsUnique();

            builder.Property(l => l.IsPrimary)
                .IsRequired();
        }
    }
}
