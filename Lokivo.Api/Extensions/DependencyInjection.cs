using FluentValidation;
using Lokivo.Application.Behaviors;
using Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization;
using Microsoft.Extensions.DependencyInjection;

namespace Lokivo.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<RegisterUserAndOrganizationCommand>();
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssemblyContaining<RegisterUserAndOrganizationCommandValidator>();

        return services;
    }
}