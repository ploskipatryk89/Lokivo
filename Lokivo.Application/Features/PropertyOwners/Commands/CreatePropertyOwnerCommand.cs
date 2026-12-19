using Lokivo.Application.Features.Common.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands
{
    public record CreatePropertyOwnerCommand : IRequest<Guid>
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public AddressDto? Address { get; init; }
    }
}
