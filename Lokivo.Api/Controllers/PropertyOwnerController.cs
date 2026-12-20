using Lokivo.Application.Features.PropertyOwners.Commands.CreatePropertyOwner;
using Lokivo.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Lokivo.Application.Features.PropertyOwners.Commands.DeletePropertyOwner;
using Lokivo.Application.Features.PropertyOwners.Commands.UpdatePropertyOwner;
using Lokivo.Application.Features.PropertyOwners.Dtos;
using Lokivo.Application.Features.PropertyOwners.Queries.GetAllPropertyOwners;
using Lokivo.Application.Features.PropertyOwners.Queries.GetPropertyOwnerById;

namespace Lokivo.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/property-owners")]

    public class PropertyOwnerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PropertyOwnerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = SystemRoles.OrganizationAdmin + "," + SystemRoles.Employee)]
        [HttpPost]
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

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = SystemRoles.OrganizationAdmin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePropertyOwner(Guid id)
        {
            var command = new DeletePropertyOwnerCommand(id);

            await _mediator.Send(command);

            return NoContent();
        }

        [Authorize(Roles = SystemRoles.OrganizationAdmin + "," + SystemRoles.Employee)]
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePropertyOwner(Guid id, [FromBody] UpdatePropertyOwnerCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { message = "ID w URL różni się od ID w body" });

            }

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = SystemRoles.OrganizationAdmin + "," + SystemRoles.Employee)]
        [ProducesResponseType(typeof(PropertyOwnerDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPropertyOwnerById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetPropertyOwnerByIdQuery(id);
            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<PropertyOwnerListDto>) , StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPropertyOwners([FromQuery] GetAllPropertyOwnersQuery query)
        {
            

            var result = await _mediator.Send(query);

            return Ok(result);
        }
    }
}
