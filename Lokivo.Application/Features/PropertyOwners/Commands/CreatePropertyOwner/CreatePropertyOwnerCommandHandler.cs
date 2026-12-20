using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Lokivo.Domain.Entities;
using Lokivo.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands.CreatePropertyOwner
{
    internal class CreatePropertyOwnerCommandHandler : IRequestHandler<CreatePropertyOwnerCommand, Guid>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _identityService;

        public CreatePropertyOwnerCommandHandler(ILokivoDbContext context, IIdentityService service)
        {
            _context = context;
            _identityService = service;
        }

        public async Task<Guid> Handle(CreatePropertyOwnerCommand request, CancellationToken cancellationToken)
        {
           

            var user = await _identityService.GetCurrentUserAsync();
            var organization = await _identityService.GetOrganizationAsync(user.Id, cancellationToken);
            if (organization == null || (request.OrganizationId.HasValue && request.OrganizationId != organization.Id))
                throw new ForbiddenException("Brak dostępu do organizacji.");

            if (organization.ManagementModel == ManagementModel.OwnProperties)
                throw new ForbiddenException("Organizacja zarządza wyłącznie własnymi nieruchomościami.");
            var exists = await _context.PropertyOwners
                .AnyAsync(p => p.ContactEmail == request.ContactEmail &&
                    p.OrganizationId == organization.Id && p.IsActive, cancellationToken);
            if (exists)
            {
                throw new ConflictException("W systemie istnieje już osoba z tym adresem E-mail");
            }


            var newPropertyOwner = new PropertyOwner
            {
                OrganizationId = organization.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                ContactEmail = request.ContactEmail,
                PhoneNumber = !string.IsNullOrWhiteSpace(request.PhoneNumber) ? request.PhoneNumber : null,


                Address = request.Address is null ? null :   new Address
                {
                    Land = request.Address.Land,
                    City = request.Address.City,
                    PostCode = request.Address.PostalCode,
                    Street = request.Address.Street,
                    HouseNumber = request.Address.HouseNumber,
                    FlatNumber = !string.IsNullOrWhiteSpace(request.Address.FlatNumber) ? request.Address.FlatNumber : null,
                    CreatedByUserId = user.Id
                   
                },

                CreatedByUserId = user.Id
            };


            _context.PropertyOwners.Add(newPropertyOwner);

            await _context.SaveChangesAsync(cancellationToken);

            return newPropertyOwner.Id;
            
        }
    }
}


