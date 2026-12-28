using MFMFMS.API.DTOs.Scripture;
using MFMFMS.Application.Features.Scripture.Commands.CreateScripture;
using MFMFMS.Application.Features.Scripture.Commands.PermanentDeleteScripture;
using MFMFMS.Application.Features.Scripture.Commands.UpdateScripture;
using MFMFMS.Application.Features.Scripture.Queries.GetScripture;
using MFMFMS.Application.Features.Scripture.Queries.GetScriptureDetail;
using MFMFMS.Application.Features.Scripture.Queries.GetScriptureExist;
using MFMFMS.Application.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace MFMFMS.API.Controllers
{
    [ApiController]
    [Route("api/scripture")]
    public class ScriptureController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ScriptureController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateScriptureDTO createScriptureDTO)
        {
            var command = new CreateScriptureCommand
            {
                ScriptureText = createScriptureDTO.ScriptureText,
                ScriptureReference = createScriptureDTO.ScriptureReference
            };
            await _mediator.Send(command);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<ScriptureDTO>> GetFirst()
        {
            return await _mediator.Send(new GetScriptureQuery());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ScriptureDetailDTO>> GetById(Guid id)
        {
            var query = new GetScriptureDetailQuery { Id = id };
            return await _mediator.Send(query);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateScriptureDTO updateScriptureDTO)
        {
            var command = new UpdateScriptureCommand
            {
                Id = id,
                ScriptureText = updateScriptureDTO.ScriptureText,
                ScriptureReference = updateScriptureDTO.ScriptureReference
            };

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:guid}/permanent")]
        public async Task<IActionResult> DeletePermanently(Guid id)
        {
            await _mediator.Send(new PermanentDeleteScriptureCommand { Id = id });
            return NoContent();
        }

        [HttpGet("exists")]
        public async Task<ActionResult<bool>> Exists([FromQuery] ScriptureExistQuery query)
        {
            var result = await _mediator.Send(query);

            return result;
        }
    }
}
