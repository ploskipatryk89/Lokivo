using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace Lokivo.Application.Abstractions
{
    public interface ILokivoDbContext
    {
        DbSet<Organization> Organizations { get; }
        DbSet<OrganizationMembership> OrganizationMemberships { get; }

        DbSet<UiText> UiTexts { get; }
        DbSet<Employee> Employees { get; }
        DbSet<PropertyOwner> PropertyOwners { get; }
        DbSet<Company> Companies { get; }
        DbSet<Address> Addresses { get; }
        DbSet<SystemAdmin> SystemAdmins { get; }
        IQueryable<Person> People { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(
    CancellationToken cancellationToken);
    }
}
