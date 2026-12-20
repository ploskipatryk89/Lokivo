using Lokivo.Application.Common.Pagination;
using Lokivo.Application.Features.PropertyOwners.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.PropertyOwners.Queries.GetAllPropertyOwners
{
    public record GetAllPropertyOwnersQuery
        (

        string? SearchQuery = null,
        bool? hasProperties = null,
        bool? hasAccount = null
        
        
        ) : PaginatedRequest, IRequest<PaginatedList<PropertyOwnerListDto>>;
    
    
}
