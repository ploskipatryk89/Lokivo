using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class UtilityMeterConfig : IEntityTypeConfiguration<UtilityMeter>
    {
        public void Configure(EntityTypeBuilder<UtilityMeter> builder)
        {
            builder.ToTable("UtilityMeters");

            builder.HasOne(u => u.Property)
                .WithMany(p => p.UtilityMeters)
                .HasForeignKey(u => u.PropertyId)
                .IsRequired();

            builder.Property(u => u.SerialNumber)
                .HasMaxLength(50);

            builder.Property(u => u.MeterType)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(u => u.MeterUnit)
               .HasConversion<string>();

            builder.Property(u => u.Location)
                .HasMaxLength(50);
               
        }
    }
}
