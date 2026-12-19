using Lokivo.Domain.Entities;
using Lokivo.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lokivo.Infrastructure.Context.Config
{
    public class PersonConfig : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.UseTpcMappingStrategy();

            builder.Property(person => person.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(person => person.LastName).HasMaxLength(100).IsRequired();
            builder.Property(person => person.ContactEmail).HasMaxLength(256);
            builder.Property(person => person.PhoneNumber).HasMaxLength(32);

            builder.HasOne(person => person.Address)
                .WithMany()
                .HasForeignKey(person => person.AddressId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Person>(person => person.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(person => person.UserId)
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL");
        }
    }
}
