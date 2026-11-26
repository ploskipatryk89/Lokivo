using Lokivo.Application.Abstractions;
using Lokivo.Application.Exceptions;
using Lokivo.Domain.Entities;
using Lokivo.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization
{
    public class RegisterUserAndOrganizationCommandHandler : IRequestHandler<RegisterUserAndOrganizationCommand, Guid>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _identityService;

        public RegisterUserAndOrganizationCommandHandler(ILokivoDbContext context, IIdentityService identityService)
        {
            _context = context;
            _identityService = identityService;
        }

        public async Task<Guid> Handle(RegisterUserAndOrganizationCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.BeginTransactionAsync(cancellationToken);

            var result = await _identityService.CreateUserAsync(request.FirstName, request.LastName, request.Email, request.Password);

            if (!result.Succeeded)
            {
                var failures = result.Errors
                    .Select(error => new ValidationFailure("Password", error))
                    .ToList();

                throw new FluentValidation.ValidationException(failures);
            }

            var organization = new Organization
            {
                Name = request.Type == OrganizationType.Private
                ? $"{request.FirstName} {request.LastName}"
                : request.OrganizationName!,

                OrganizationType = request.Type,

                ManagementModel = request.Type == OrganizationType.Private
                ? ManagementModel.OwnProperties
                : request.model,

                TaxNumber = request.Type == OrganizationType.Company
                ? request.TaxNumber
                : null

            };

            if (result.UserId is not Guid userId)
            {
                throw new InvalidOperationException(
                    "Nie udało się uzyskać identyfikatora użytkownika.");
            }

            var member = new OrganizationMembership
            {
                UserId = userId,
                Organization = organization,
                Role = OrganizationRole.Administrator
            };

            _context.Organizations.Add(organization);
            _context.OrganizationMemberships.Add(member);

           await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return organization.Id;
        }
    }
}
