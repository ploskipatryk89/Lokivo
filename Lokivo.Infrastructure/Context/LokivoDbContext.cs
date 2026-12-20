using Lokivo.Application.Abstractions;
using Lokivo.Domain.Entities;
using Lokivo.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

public class LokivoDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, ILokivoDbContext
{
    public LokivoDbContext(DbContextOptions<LokivoDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organization> Organizations => Set<Organization>();

    public DbSet<UiText> UiTexts => Set<UiText>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PropertyOwner> PropertyOwners => Set<PropertyOwner>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Address> Addresses => Set<Address>();

    public DbSet<Equipment> Equipments => Set<Equipment>();

    public DbSet<Image> Images => Set<Image>();
    public DbSet<Lease> Leases => Set<Lease>();

    public DbSet<LeaseTenant> LeaseTenants => Set<LeaseTenant>();

    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();

    public DbSet<MeterReading> MeterReadings => Set<MeterReading>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<Property> Properties => Set<Property>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Technician> Technicians => Set<Technician>();

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<UtilityMeter> UtilityMeters => Set<UtilityMeter>();
    public DbSet<SystemAdmin> SystemAdmins => Set<SystemAdmin>();

    public IQueryable<Person> People => Set<Person>().AsNoTracking();

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        return Database.BeginTransactionAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>().HasOne(u => u.Organization).WithMany()
            .HasForeignKey(u => u.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        builder.ApplyConfigurationsFromAssembly(typeof(LokivoDbContext).Assembly);
    }
}

