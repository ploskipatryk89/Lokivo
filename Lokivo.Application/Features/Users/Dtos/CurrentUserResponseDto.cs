using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Dtos
{
    public record CurrentUserResponseDto
    (
        string Id,
        string Email,
        string FirstName,
        string LastName,
        string FullName,
        string Initials,
        List<string> SystemRoles,
        List<CurrentUserOrganizationDto> Organizations

    );
    
}
