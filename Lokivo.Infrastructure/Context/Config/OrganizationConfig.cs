using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class OrganizationConfig : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("Organizations");
            builder.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(o => o.OrganizationType)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(o => o.ManagementModel)
                .IsRequired()
                .HasConversion<string>();

            builder.HasIndex(o => o.TaxNumber)
                .IsUnique();

            builder.Property(o => o.TaxNumber)
                .HasMaxLength(10);
                
        }
    }
}
