using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class RoomConfig : IEntityTypeConfiguration<Room>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("Rooms");

            builder.Property(r => r.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasOne(r => r.Property)
                .WithMany(p => p.Rooms)
                .IsRequired();

            builder.Property(r => r.RoomType)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(r => r.AreaM2)
                .HasPrecision(18, 2)
                .IsRequired();




        }
    }
}
