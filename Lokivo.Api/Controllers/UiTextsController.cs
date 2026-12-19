using Lokivo.Application.Features.UiTexts.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Lokivo.Api.Controllers
{
    [ApiController]
  

    public class UiTextsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UiTextsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("api/ui-texts")]
        [ProducesResponseType(typeof(Dictionary<string, string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetUiTextsQuery();

            var result = await _mediator.Send(query);

            return Ok(result);
        }
    }
}
