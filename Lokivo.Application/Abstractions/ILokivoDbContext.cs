using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Abstractions
{
    public interface ILokivoDbContext
    {
        DbSet<Organization> Organizations { get; }
        DbSet<OrganizationMembership> OrganizationMemberships { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(
    CancellationToken cancellationToken);
    }
}
