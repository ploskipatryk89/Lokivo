using Lokivo.Application.Features.PropertyOwners.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lokivo.Api.Controllers
{
    [ApiController]
    [Authorize]
    public class PropertyOwnerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PropertyOwnerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("api/propertyOwner/createPropertyOwner")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreatePropertyOwner(
     [FromBody] CreatePropertyOwnerCommand command)
        {
            var propertyOwnerId = await _mediator.Send(command);

            return StatusCode(StatusCodes.Status201Created, propertyOwnerId);
        }
    }
}
