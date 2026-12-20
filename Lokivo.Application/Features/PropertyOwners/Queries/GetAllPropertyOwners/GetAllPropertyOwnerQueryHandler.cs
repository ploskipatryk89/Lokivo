using Lokivo.Application.Abstractions;
using Lokivo.Application.Common.Pagination;
using Lokivo.Application.Exceptions;
using Lokivo.Application.Features.PropertyOwners.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Lokivo.Application.Features.PropertyOwners.Queries.GetAllPropertyOwners
{
    public class GetAllPropertyOwnerQueryHandler : IRequestHandler<GetAllPropertyOwnersQuery, PaginatedList<PropertyOwnerListDto>>
    {
        private readonly ILokivoDbContext _context;
        private readonly IIdentityService _service;

        public GetAllPropertyOwnerQueryHandler(ILokivoDbContext context, IIdentityService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<PaginatedList<PropertyOwnerListDto>> Handle(GetAllPropertyOwnersQuery request, CancellationToken cancellationToken)
        {
            var user = await _service.GetCurrentUserAsync();

            var organization = await _service.GetOrganizationAsync(user.Id, cancellationToken);

            if (organization == null)
            {
                throw new ForbiddenException("Brak dostepu do organizacji");
            }

            if (organization.ManagementModel == Domain.Enums.ManagementModel.OwnProperties)
            {
                throw new ForbiddenException("Nie masz uprawnień do wykonania tej akcji");
            }



            var query = _context.PropertyOwners
                .AsNoTracking()
                .Include(p => p.Properties)
                .Include(p => p.Address)
                .Where(p => p.OrganizationId == organization.Id && p.IsActive);
             


            if (!string.IsNullOrWhiteSpace(request.SearchQuery))
            {
                var search = request.SearchQuery.Trim().ToLower();
                query = query.Where(p => p.FirstName.ToLower().Contains(search)
                || p.LastName.ToLower().Contains(search)
                || p.ContactEmail.ToLower().Contains(search)
                || (p.PhoneNumber != null && p.PhoneNumber.Contains(search)));
            }

            if (request.hasProperties.HasValue)
            {
                if (request.hasProperties == true)
                {
                    query = query.Where(p => p.Properties.Any(x => x.IsActive));
                } else
                {
                    query = query.Where(p => !p.Properties.Any(x => x.IsActive));
                }
            }


            if (request.hasAccount.HasValue)
            {
                if (request.hasAccount == true)
                {
                    query = query.Where(p => p.UserId != null);
                } else
                {
                    query = query.Where(p => p.UserId == null);
                }
            }


            var propertyOwners = query
                 .OrderBy(p => p.CreatedAt)
                 .ThenBy(p => p.Id)
                .Select(p => new PropertyOwnerListDto(
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.ContactEmail,
                    p.PhoneNumber,
                    p.Properties.Count(x => x.IsActive),
                    p.UserId != null
                ));

            var result = await PaginatedList<PropertyOwnerListDto>.CreateAsync(
                propertyOwners,
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            return result;

        }
    }
}
