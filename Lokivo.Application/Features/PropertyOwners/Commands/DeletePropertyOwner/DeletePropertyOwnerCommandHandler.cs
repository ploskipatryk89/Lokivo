using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.DeletePropertyOwner
{
    public class DeletePropertyOwnerCommandHandler : IRequestHandler<DeletePropertyOwnerCommand, Unit>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _service;

        public DeletePropertyOwnerCommandHandler(ILokivoDbContext context, IIdentityService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<Unit> Handle(DeletePropertyOwnerCommand request, CancellationToken cancellationToken)
        {
            var currentUser = await _service.GetCurrentUserAsync();

            var organization = await _service.GetOrganizationAsync(currentUser.Id, cancellationToken);

            if (organization == null)
            {
                throw new ForbiddenException("Brak dostêpu do organizacji");
            }
            var propertyOwner = await _context.PropertyOwners
                .Include(p => p.Properties)
                .SingleOrDefaultAsync(p => p.Id == request.Id && p.OrganizationId == organization.Id, cancellationToken);

            if (propertyOwner == null)
            {
                throw new NotFoundException("Nie znaleziono klienta");
            }

            if (propertyOwner.Properties.Any())
            {
                throw new ConflictException("Nie mo¿na usun¹æ klienta, który ma nieruchomoœæ w systemie");
            }

            propertyOwner.IsActive = false;
            propertyOwner.DeletedAt = propertyOwner.UpdatedAt = DateTime.UtcNow;
            
            propertyOwner.DeletedByUserId = currentUser.Id;

            await _context.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
