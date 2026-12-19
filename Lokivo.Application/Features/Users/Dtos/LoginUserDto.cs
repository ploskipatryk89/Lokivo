using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Dtos
{
    public record LoginUserDto
    (
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
       IReadOnlyList<string> SystemRoles
    );
    
}
