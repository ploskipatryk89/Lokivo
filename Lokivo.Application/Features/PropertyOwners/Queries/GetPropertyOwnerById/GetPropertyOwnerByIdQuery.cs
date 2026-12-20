using Lokivo.Application.Features.PropertyOwners.Dtos;
using MediatR;

namespace Lokivo.Application.Features.PropertyOwners.Queries.GetPropertyOwnerById
{
    public record GetPropertyOwnerByIdQuery(Guid Id) : IRequest<PropertyOwnerDetailsDto>;
}
