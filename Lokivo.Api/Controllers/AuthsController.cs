using Lokivo.Application.Features.Users.Commands.RegisterUserAndOrganization;
using MediatR;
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

        [HttpPost("api/auth/register")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterUserAndOrganization([FromBody ] RegisterUserAndOrganizationCommand command, CancellationToken cancellationToken)
        {
            var organizationId = await _mediator.Send(command, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, organizationId);
        }
    }
}
