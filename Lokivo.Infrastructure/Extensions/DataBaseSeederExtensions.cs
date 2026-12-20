using Lokivo.Infrastructure.Identity;
using Lokivo.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lokivo.Infrastructure.Extensions
{
    public static class DatabaseSeederExtensions
    {
        public static async Task SeedDatabaseAsync(
            this IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var configuration = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            var context = scope.ServiceProvider.GetRequiredService<LokivoDbContext>();

            await SystemRoleSeeder.SeedAsync(roleManager);
            await SystemAdminSeeder.SeedAsync(userManager, configuration, context);
            await UiTextSeeder.SeedAsync(context);
        }
    }
}