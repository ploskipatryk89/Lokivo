using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lokivo.Infrastructure.Context.Config
{
    public class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");
            builder.Property(employee => employee.EmployeeNumber).HasMaxLength(50);
            builder.Property(employee => employee.Position).HasMaxLength(150);

            builder.HasOne(employee => employee.Company)
                .WithMany(company => company.Employees)
                .HasForeignKey(employee => employee.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
