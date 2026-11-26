using Lokivo.Application.Abstractions;
using Lokivo.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ILokivoDbContext>(sp =>
            sp.GetRequiredService<LokivoDbContext>());
            services.AddDbContext<LokivoDbContext>(ctx => ctx.UseSqlServer(configuration.GetConnectionString("LokivoCS")));
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddIdentityConfiguration();

            return services;
        }

        
    }
}
