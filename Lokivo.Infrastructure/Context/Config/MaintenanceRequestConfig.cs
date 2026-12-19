using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class MaintenanceRequestConfig : IEntityTypeConfiguration<MaintenanceRequest>
    {
        public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
        {
            builder.ToTable("MaintenanceRequests");

            builder.Property(m => m.MaintenanceStatus)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(m => m.RequestNumber)
                .IsUnique();

            builder.HasOne(m => m.Organization)
                .WithMany(o => o.MaintenanceRequests)
                .HasForeignKey(m => m.OrganizationId)
                .IsRequired();

            builder.HasOne(m => m.Property)
                .WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(m => m.PropertyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(m => m.ReportedByTenant)
                .WithMany(t => t.MaintenanceRequests)
                .HasForeignKey(m => m.ReportedByTenantId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(m => m.AssignedTechnician)
                .WithMany(t => t.AssignedRequests)
                .HasForeignKey(m => m.AssignedTechnicianId);

            builder.Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.Description)
                .HasMaxLength(500);

            builder.Property(m => m.Category)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(m => m.Priority)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(m => m.MaintenanceStatus)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(m => m.RepairCost)
                .HasPrecision(18, 2);

            builder.Property(m => m.TechnicianNotes)
                .HasMaxLength(500);

        }
    }
}
