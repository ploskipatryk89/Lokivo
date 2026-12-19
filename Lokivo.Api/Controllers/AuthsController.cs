using Lokivo.Application.Features.Users.Commands.Login;
using Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization;
using Lokivo.Application.Features.Users.Dtos;
using Lokivo.Application.Features.Users.Queries.GetCurrentUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lokivo.Api.Controllers
{
    [ApiController]
    public class AuthsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("api/auth/register")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterUserAndOrganization(
            [FromBody] RegisterUserAndOrganizationCommand command,
            CancellationToken cancellationToken)
        {
            var organizationId = await _mediator.Send(
                command,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                organizationId);
        }

        [AllowAnonymous]
        [HttpPost("api/auth/login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
            [FromBody] LoginCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                command,
                cancellationToken);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("api/auth/me")]
        [ProducesResponseType(typeof(CurrentUserResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCurrentUser(
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetCurrentUserQuery(),
                cancellationToken);

            return Ok(result);
        }
    }
}
