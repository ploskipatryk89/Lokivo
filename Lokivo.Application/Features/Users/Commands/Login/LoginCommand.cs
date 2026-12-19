using Lokivo.Application.Features.Users.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Features.Users.Commands.Login
{
    public record LoginCommand
    (
        string Email,
        string Password

    ) : IRequest<LoginResponseDto>;
    
}
