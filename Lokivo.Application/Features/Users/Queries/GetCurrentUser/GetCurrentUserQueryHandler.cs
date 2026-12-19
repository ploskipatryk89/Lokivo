using Lokivo.Application.Abstractions;
using Lokivo.Application.Features.Users.Dtos;
using Lokivo.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Lokivo.Application.Features.Users.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler
    : IRequestHandler<GetCurrentUserQuery, CurrentUserResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly ILokivoDbContext _context;

    public GetCurrentUserQueryHandler(
        IIdentityService identityService,
        ILokivoDbContext context)
    {
        _identityService = identityService;
        _context = context;
    }

    public async Task<CurrentUserResponseDto> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _identityService.GetCurrentUserAsync();

        var person = await _context.People
            .Where(x => x.UserId == user.Id)
            .Select(x => new { x.FirstName, x.LastName })
            .SingleOrDefaultAsync(cancellationToken);

        

        var firstName = person?.FirstName ?? string.Empty;
        var lastName = person?.LastName ?? string.Empty;
        var fullName = $"{firstName} {lastName}".Trim();

        var initials = string.Concat(
            firstName.Take(1).Concat(lastName.Take(1)))
            .ToUpperInvariant();

        var organizations = await _context.OrganizationMemberships
            .AsNoTracking()
            .Where(x => x.UserId == user.Id)
            .Select(x => new
            {
                x.OrganizationId,
                Name = x.Organization.OrganizationType == OrganizationType.Private
                    ? "Moja przestrzeń"
                    : (_context.Companies
                        .Where(company => company.OrganizationId == x.OrganizationId)
                        .Select(company => company.LegalName)
                        .FirstOrDefault() ?? "Firma"),
                x.Organization.OrganizationType,
                x.Organization.ManagementModel,
                x.Role
            })
            .OrderBy(x => x.Name)
            .ThenBy(x => x.OrganizationId)
            .Select(x => new CurrentUserOrganizationDto(
                x.OrganizationId,
                x.Name,
                x.OrganizationType,
                x.ManagementModel,
                x.Role))
            .ToListAsync(cancellationToken);

        return new CurrentUserResponseDto(
            user.Id.ToString(),
            user.Email,
            firstName,
            lastName,
            fullName,
            initials,
            user.SystemRoles.ToList(),
            organizations);
    }
}