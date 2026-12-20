using Lokivo.Application.Features.Common.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.UpdatePropertyOwner
{
    public record UpdatePropertyOwnerCommand(
        
        Guid Id,
        string FirstName,
        string LastName,
        string ContactEmail,
        string? PhoneNumber,
        AddressDto? Address
        ) : IRequest<Unit>;
    
    
}
