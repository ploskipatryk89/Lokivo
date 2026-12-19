using Lokivo.Application.Abstractions;
using Lokivo.Infrastructure.Authentication;
using Lokivo.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lokivo.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Database
            services.AddDbContext<LokivoDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("LokivoCS")));

            services.AddScoped<ILokivoDbContext>(provider =>
                provider.GetRequiredService<LokivoDbContext>());

            // Identity
            services.AddIdentityConfiguration();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddHttpContextAccessor();

            // JWT
            services.AddJwtAuthentication(configuration);

            return services;
        }
    }
}