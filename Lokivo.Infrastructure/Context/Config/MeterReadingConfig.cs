using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class MeterReadingConfig : IEntityTypeConfiguration<MeterReading>
    {
        public void Configure(EntityTypeBuilder<MeterReading> builder)
        {
            builder.ToTable("MeterReadings");

            builder.HasOne(m => m.UtilityMeter)
                .WithMany(u => u.Readings)
                .HasForeignKey(m => m.UtilityMeterId)
                .IsRequired();

            builder.Property(m => m.Value)
                .HasPrecision(18, 3)
                .IsRequired();

            builder.Property(m => m.ReadingDate)
                .IsRequired();

            builder.Property(m => m.ReadingType)
                .HasConversion<string>()
                .IsRequired();

            builder.HasOne(m => m.Image)
                .WithMany()
                .HasForeignKey(m => m.ImageId);

        }
    }
}
