using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Lokivo.Application.Features.Properties.Dtos;
using Lokivo.Application.Features.PropertyOwners.Dtos;
using Lokivo.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Lokivo.Application.Features.PropertyOwners.Queries.GetPropertyOwnerById
{
    public class GetPropertyOwnerByIdQueryHandler : IRequestHandler<GetPropertyOwnerByIdQuery, PropertyOwnerDetailsDto>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _service;

        public GetPropertyOwnerByIdQueryHandler(ILokivoDbContext context, IIdentityService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<PropertyOwnerDetailsDto> Handle(GetPropertyOwnerByIdQuery request, CancellationToken cancellationToken)
        {
            var currentUser = await _service.GetCurrentUserAsync();
            var organization = await _service.GetOrganizationAsync(currentUser.Id, cancellationToken);

            if (organization == null)
            {
                throw new ForbiddenException("Brak dostępu do organizacji");
            }

            if (organization.ManagementModel == ManagementModel.OwnProperties)
            {
                throw new ForbiddenException("Nie masz uprawnień do wykonania tej akcji");
            }

            var propertyOwner = await _context.PropertyOwners
                .AsNoTracking()
                .Include(p => p.Address)
                .Include(p => p.Properties)
                .Where(p => p.Id == request.Id && p.OrganizationId == organization.Id && p.IsActive)
                .Select(p => new PropertyOwnerDetailsDto(
                    p.FirstName,
                    p.LastName,
                    p.ContactEmail,
                    p.PhoneNumber,
                    p.UserId != null,
                    p.Properties
                        .Where(x => x.IsActive && x.OrganizationId == organization.Id)
                        .Select(x => new PropertyListDto(
                            x.Id,
                            p.FirstName + " " + p.LastName,
                            x.Address.City + ", " + x.Address.Street + " " + x.Address.HouseNumber +
                                (string.IsNullOrEmpty(x.Address.FlatNumber) ? "" : "/" + x.Address.FlatNumber),
                            x.AreaM2,
                            x.Rooms.Count(r => r.IsActive &&
                                (r.RoomType == RoomType.StandardRoom || r.RoomType == RoomType.LivingRoom)),
                            x.PropertyType.ToString(),
                            x.PropertyStatus.ToString(),
                            x.Floor
                        ))
                        .ToList()
                ))
                .FirstOrDefaultAsync(cancellationToken);

            if (propertyOwner == null)
            {
                throw new NotFoundException("Nie znaleziono klienta");
            }

            return propertyOwner;
        }
    }
}
