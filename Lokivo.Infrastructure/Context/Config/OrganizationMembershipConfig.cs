using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class OrganizationMembershipConfig : IEntityTypeConfiguration<OrganizationMembership>
    {
        public void Configure(EntityTypeBuilder<OrganizationMembership> builder)
        {
            builder.ToTable("OrganizationMemberships");
            builder.HasIndex(o => new { o.UserId, o.OrganizationId })
            .IsUnique();

            builder.Property(o => o.Role)
                .IsRequired()
                .HasConversion<string>();


        }
    }
}
