using FluentValidation;
using FluentValidation.Results;
using Lokivo.Application.Abstractions;
using Lokivo.Domain.Entities;
using Lokivo.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ConflictException = Lokivo.Application.Exceptions.ConflictException;

namespace Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization;

public class RegisterUserAndOrganizationCommandHandler
    : IRequestHandler<RegisterUserAndOrganizationCommand, Guid>
{
    private readonly ILokivoDbContext _context;
    private readonly IIdentityService _identityService;

    public RegisterUserAndOrganizationCommandHandler(
        ILokivoDbContext context,
        IIdentityService identityService)
    {
        _context = context;
        _identityService = identityService;
    }

    public async Task<Guid> Handle(
        RegisterUserAndOrganizationCommand request,
        CancellationToken cancellationToken)
    {
        var organizationType = request.Type;
        var isPrivate = organizationType == OrganizationType.Private;

        if (!isPrivate && await _context.Companies.AnyAsync(
            company => company.TaxNumber == request.TaxNumber, cancellationToken))
        {
            throw new ConflictException("Firma z tym numerem NIP jest już zarejestrowana.");
        }

        await using var transaction =
            await _context.BeginTransactionAsync(cancellationToken);

        var result = await _identityService.CreateUserAsync(
            request.Email,
            request.Password);

        if (!result.Succeeded)
        {
            var failures = result.Errors
                .Select(error => new ValidationFailure("Registration", error))
                .ToList();

            throw new ValidationException(failures);
        }

        var userId = result.UserId
            ?? throw new InvalidOperationException(
                "Identity zgłosiło sukces bez identyfikatora użytkownika.");

        var organization = new Organization
        {
            OrganizationType = organizationType,
            ManagementModel = isPrivate
                ? ManagementModel.OwnProperties
                : request.model
        };

        var membership = new OrganizationMembership
        {
            UserId = userId,
            Organization = organization,
            Role = OrganizationRole.Administrator
        };

        _context.Organizations.Add(organization);
        _context.OrganizationMemberships.Add(membership);

        if (isPrivate)
        {
            var propertyOwner = new PropertyOwner
            {
                Organization = organization,
                FirstName = request.FirstName,
                LastName = request.LastName,
                ContactEmail = request.Email,
                UserId = userId
            };

            _context.PropertyOwners.Add(propertyOwner);
        }
        else
        {
            var company = new Company
            {
                Organization = organization,
                LegalName = request.OrganizationName,
                TaxNumber = request.TaxNumber
            };

            var employee = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                ContactEmail = request.Email,
                UserId = userId,
                Company = company
            };

            _context.Companies.Add(company);
            _context.Employees.Add(employee);
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return organization.Id;
    }
}
