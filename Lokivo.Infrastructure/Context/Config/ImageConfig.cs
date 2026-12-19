using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class ImageConfig : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.ToTable("Images");

            builder.Property(i => i.OrganizationId)
                .IsRequired();

            builder.HasIndex(i => i.OrganizationId)
                .IsUnique();

            builder.Property(i => i.FileName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(i => i.Url)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(i => i.ContentType)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(i => i.IsMain)
                .IsRequired();

            builder.HasOne(i => i.Property)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.PropertyId);

            builder.HasOne(i => i.Equipment)
                .WithMany(e => e.Images)
                .HasForeignKey(e => e.EquipmentId);

            builder.HasOne(i => i.MaintenanceRequest)
                .WithMany(m => m.Images)
                .HasForeignKey(i => i.MaintenanceRequestId);


        }
    }
}
