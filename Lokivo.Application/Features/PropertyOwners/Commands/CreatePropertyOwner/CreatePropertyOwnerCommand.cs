using Lokivo.Application.Features.Common.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.CreatePropertyOwner
{
    public record CreatePropertyOwnerCommand
    (
        string FirstName,
        string LastName,
        string ContactEmail,
        string? PhoneNumber,
        AddressDto? Address,
        Guid? OrganizationId = null

    ) : IRequest<Guid>;



}
