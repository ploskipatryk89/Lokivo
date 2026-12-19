using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Lokivo.Application.Features.Users.Dtos
{
    public record LoginResponseDto
    (
        string AccessToken,
        LoginUserDto User,
        IReadOnlyList<LoginOrganizationDto> Organizations
    );
       
    
}
