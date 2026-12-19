using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class EquipmentConfig : IEntityTypeConfiguration<Equipment>
    {
        public void Configure(EntityTypeBuilder<Equipment> builder)
        {
            builder.ToTable("Equipments");

            builder.HasOne(e => e.Property)
                .WithMany(p => p.Equipments)
                .HasForeignKey(e => e.PropertyId)
                .IsRequired();

            builder.HasOne(e => e.Room)
                .WithMany(r => r.Equipments)
                .HasForeignKey(e => e.RoomId);

            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Brand)
                .HasMaxLength(100);

            builder.Property(e => e.Model)
               .HasMaxLength(100);

            builder.Property(e => e.SerialNumber)
                .HasMaxLength(50);

            builder.Property(e => e.Quantity)
                .IsRequired();

            builder.Property(e => e.Condition)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(e => e.EstimatedValue)
                .HasPrecision(18, 2);

            builder.Property(e => e.Notes)
                .HasMaxLength(500);



        }
    }
}
