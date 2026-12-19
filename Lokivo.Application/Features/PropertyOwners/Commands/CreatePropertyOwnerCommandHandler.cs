using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Lokivo.Domain.Entities;
using Lokivo.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Commands
{
    internal class CreatePropertyOwnerCommandHandler : IRequestHandler<CreatePropertyOwnerCommand, Guid>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _service;

        public CreatePropertyOwnerCommandHandler(ILokivoDbContext context, IIdentityService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<Guid> Handle(CreatePropertyOwnerCommand request, CancellationToken cancellationToken)
        {
           await _context.BeginTransactionAsync(cancellationToken);

            var user = await _service.GetCurrentUserAsync();

            var organizationMembership = await _context.OrganizationMemberships
                .Include(o => o.Organization)
            .SingleAsync(o => o.UserId == user.Id, cancellationToken);


            if (organizationMembership.Role is not (OrganizationRole.Administrator or OrganizationRole.Employee))
                {
                throw new ForbiddenException("Nie masz uprawnień do wykonania tej akcji");
                }


            if (organizationMembership.Organization.ManagementModel == Domain.Enums.ManagementModel.OwnProperties)
            {
                throw new ForbiddenException("Organiyacja nie może dodawać właścicieli nieruchomości");
            }
           
                var exists = await _context.PropertyOwners
                .AnyAsync(p => p.ContactEmail == request.ContactEmail && organizationMembership.OrganizationId == organizationMembership.OrganizationId, cancellationToken);


            
            if (exists)
            {
                throw new ConflictException("W systemie istnieje już osoba z tym adresem E-mail");
            }


            var newPropertyOwner = new PropertyOwner
            {
                OrganizationId = organizationMembership.OrganizationId,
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
