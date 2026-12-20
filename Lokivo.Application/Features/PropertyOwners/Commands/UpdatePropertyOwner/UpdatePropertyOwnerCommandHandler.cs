using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Lokivo.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.UpdatePropertyOwner
{
    public class UpdatePropertyOwnerCommandHandler : IRequestHandler<UpdatePropertyOwnerCommand, Unit>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _service;

        public UpdatePropertyOwnerCommandHandler(ILokivoDbContext context, IIdentityService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<Unit> Handle(UpdatePropertyOwnerCommand request, CancellationToken cancellationToken)
        {
            var currentUser = await _service.GetCurrentUserAsync();

            var organization = await _service.GetOrganizationAsync(currentUser.Id, cancellationToken);

            if (organization == null)
            {
                throw new ForbiddenException("Brak dostępu do organizacji");
            }
            var propertyOwner = await _context.PropertyOwners
                .Include(p => p.Address)
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.OrganizationId == organization.Id && p.IsActive);

            if (propertyOwner == null)
            {
                throw new NotFoundException("Nie znaleziono klienta");
            }

            propertyOwner.FirstName = request.FirstName;
            propertyOwner.LastName = request.LastName;
            propertyOwner.ContactEmail = request.ContactEmail;
            propertyOwner.PhoneNumber = request.PhoneNumber;

            if (request.Address != null)
            {
                if (propertyOwner.Address == null)
                {
                    propertyOwner.Address = new Address();
                }

                propertyOwner.Address.Land = request.Address.Land;
                propertyOwner.Address.City = request.Address.City;
                propertyOwner.Address.PostCode = request.Address.PostalCode;
                propertyOwner.Address.Street = request.Address.Street;
                propertyOwner.Address.HouseNumber = request.Address.HouseNumber;
                propertyOwner.Address.FlatNumber = request.Address.FlatNumber;
            }
            else
            {
                propertyOwner.Address = null;
            }

            return Unit.Value;
        }
    }


}
