using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lokivo.Infrastructure.Context.Config
{
    public class PropertyOwnerConfig : IEntityTypeConfiguration<PropertyOwner>
    {
        public void Configure(EntityTypeBuilder<PropertyOwner> builder)
        {
            builder.ToTable("PropertyOwners");

            builder.HasOne(p => p.Organization)
                .WithMany(o => o.PropertyOwners)
                .HasForeignKey(p => p.OrganizationId)
                .IsRequired();

        }
    }
}
