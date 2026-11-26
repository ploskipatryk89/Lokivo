using Lokivo.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization
{
    public record RegisterUserAndOrganizationCommand : IRequest<Guid>
    {
        public OrganizationType Type { get; init; }
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string RepeatedPassword { get; init; } = string.Empty;

        //Organizacja
        public string? OrganizationName { get; init; } = string.Empty;
        public string? TaxNumber { get; init;  } 

        public ManagementModel model { get; init; }

    }
}
