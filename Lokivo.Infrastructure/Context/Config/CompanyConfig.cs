using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lokivo.Infrastructure.Context.Config
{
    public class CompanyConfig : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("Companies");
            builder.Property(company => company.LegalName).HasMaxLength(255).IsRequired();
            builder.Property(company => company.TaxNumber).HasMaxLength(10).IsUnicode(false).IsRequired();

            builder.HasIndex(c => c.TaxNumber)
                .IsUnique();

            builder.HasOne(company => company.Organization)
                .WithOne()
                .HasForeignKey<Company>(company => company.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(company => company.RegisteredAddress)
                .WithMany()
                .HasForeignKey("RegisteredAddressId")
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
