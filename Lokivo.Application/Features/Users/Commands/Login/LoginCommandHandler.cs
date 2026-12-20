using Lokivo.Application.Abstractions;
using Lokivo.Application.Features.Users.Dtos;
using Lokivo.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Lokivo.Application.Features.Users.Commands.Login;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly ILokivoDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(
        ILokivoDbContext context,
        IIdentityService identityService,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.LoginAsync(
            request.Email,
            request.Password);

        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException(
                "Nieprawidłowy adres e-mail lub hasło albo konto jest niedostępne.");
        }

        var userId = result.UserId
            ?? throw new InvalidOperationException(
                "Nie udało się uzyskać identyfikatora użytkownika.");

        var user = await _identityService.GetUserAsync(userId);

        var person = await _context.People
    .Where(x => x.UserId == userId)
    .Select(x => new { x.FirstName, x.LastName })
    .SingleOrDefaultAsync(cancellationToken);

        var org = await _identityService.GetOrganizationAsync(userId, cancellationToken);
        List<LoginOrganizationDto> organizations = org is null ? [] :
            [new(org.Id, org.Name, org.OrganizationType, org.ManagementModel, org.Role)];

        var accessToken = await _jwtTokenService.GenerateTokenAsync(userId);

        var userDto = new LoginUserDto(
            user.Id,
            person?.FirstName ?? string.Empty,
            person?.LastName ?? string.Empty,
            user.Email,
            user.SystemRoles);

        return new LoginResponseDto(accessToken, userDto, organizations);
    }
}
