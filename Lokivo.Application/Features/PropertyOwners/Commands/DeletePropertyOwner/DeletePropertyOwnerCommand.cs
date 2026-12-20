using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.DeletePropertyOwner
{
    public record DeletePropertyOwnerCommand(Guid Id) : IRequest<Unit>;
    
    
}
