using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class PropertyConfig : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("Properties");

            builder.HasOne(p => p.Organization)
                .WithMany(p => p.Properties)
                .HasForeignKey(p => p.OrganizationId)
                .IsRequired();

            builder.HasOne(p => p.PropertyOwner)
                .WithMany(p => p.Properties)
                .HasForeignKey(p => p.PropertyOwnerId);

            builder.HasOne(p => p.Address)
                .WithMany()
                .HasForeignKey(p => p.AddressId)
                .IsRequired();

            builder.Property(p => p.InternalName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.PropertyType)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(p => p.AreaM2)
                .IsRequired()
                .HasPrecision(18, 3);

            builder.Property(p => p.Description)
                .HasMaxLength(500);

            builder.Property(p => p.PropertyStatus)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(p => p.HasElevator)
                .IsRequired();

            builder.Property(p => p.LandAndMortgageRegisterNumber)
                .HasMaxLength(15);





        }
    }
}
