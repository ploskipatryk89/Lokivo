using Lokivo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Dtos
{
    public record CurrentUserOrganizationDto
    (
        Guid Id,
        string Name,
        OrganizationType OrganizationType,
        ManagementModel ManagementModel,
        OrganizationRole Role

    );
    
}
