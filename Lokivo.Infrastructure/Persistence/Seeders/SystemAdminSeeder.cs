using Lokivo.Application.Abstractions;
using Lokivo.Application.Common;
using Lokivo.Domain.Entities;
using Lokivo.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Lokivo.Infrastructure.Persistence.Seeders;

public static class SystemAdminSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILokivoDbContext context,
        CancellationToken cancellationToken = default)
    {
        var email = configuration["SystemAdmin:Email"]?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("Uzupełnij SystemAdmin:Email.");
        }

        await using var transaction =
            await context.BeginTransactionAsync(cancellationToken);

        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            var password = configuration["SystemAdmin:Password"];

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Uzupełnij SystemAdmin:Password, aby utworzyć konto administratora.");
            }

            admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(admin, password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Nie udało się utworzyć administratora systemu: " +
                    string.Join(", ", createResult.Errors.Select(x => x.Description)));
            }

            var roleResult = await userManager.AddToRoleAsync(
                admin,
                SystemRoles.SystemAdmin);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Nie udało się przypisać roli administratora systemu: " +
                    string.Join(", ", roleResult.Errors.Select(x => x.Description)));
            }
        }
        else if (!await userManager.IsInRoleAsync(admin, SystemRoles.SystemAdmin))
        {
            throw new InvalidOperationException(
                "Adres e-mail administratora systemu jest już przypisany do innego konta.");
        }

        var adminId = admin.Id;
        var hasProfile = await context.People
            .OfType<SystemAdmin>()
            .AnyAsync(x => x.UserId == adminId, cancellationToken);

        if (!hasProfile)
        {
            var firstName = configuration["SystemAdmin:FirstName"]?.Trim();
            var lastName = configuration["SystemAdmin:LastName"]?.Trim();

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                throw new InvalidOperationException(
                    "Uzupełnij SystemAdmin:FirstName i SystemAdmin:LastName.");
            }

            context.SystemAdmins.Add(new SystemAdmin
            {
                UserId = adminId,
                FirstName = firstName,
                LastName = lastName
            });

            await context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }
}