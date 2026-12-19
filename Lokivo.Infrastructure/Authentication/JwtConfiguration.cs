using Lokivo.Application.Abstractions;
using Lokivo.Infrastructure.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Lokivo.Infrastructure.Authentication
{
    public static class JwtConfiguration
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var section = configuration.GetSection(JwtOptions.SectionName);

            services.Configure<JwtOptions>(section);

            var options = section.Get<JwtOptions>()
                ?? throw new InvalidOperationException(
                    "Brak konfiguracji JWT.");

            if (string.IsNullOrWhiteSpace(options.Secret) ||
                Encoding.UTF8.GetByteCount(options.Secret) < 32)
            {
                throw new InvalidOperationException(
                    "Klucz JWT musi mieć co najmniej 32 bajty.");
            }

            if (string.IsNullOrWhiteSpace(options.Issuer) ||
                string.IsNullOrWhiteSpace(options.Audience) ||
                options.ExpiryInMinutes <= 0)
            {
                throw new InvalidOperationException(
                    "Nieprawidłowa konfiguracja JWT.");
            }

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(jwt =>
                {
                    jwt.MapInboundClaims = true;

                    jwt.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer = options.Issuer,
                            ValidAudience = options.Audience,

                            IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(options.Secret)),

                            NameClaimType = ClaimTypes.NameIdentifier,
                            RoleClaimType = ClaimTypes.Role,

                            ClockSkew = TimeSpan.Zero
                        };
                });

            services.AddAuthorization();

            services.AddScoped<IJwtTokenService, JwtTokenService>();

            return services;
        }
    }
}