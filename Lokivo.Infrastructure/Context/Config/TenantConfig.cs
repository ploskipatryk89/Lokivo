using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class TenantConfig : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("Tenants");

            builder.HasOne(t => t.Organization)
                .WithMany(o => o.Tenants)
                .HasForeignKey(t => t.OrganizationId)
                .IsRequired();

            builder.Property(t => t.Pesel)
                .HasMaxLength(11);

            builder.Property(t => t.IdCardNumber)
                .HasMaxLength(50);

            builder.Property(t => t.Notes)
                .HasMaxLength(500);


        }
    }
}
