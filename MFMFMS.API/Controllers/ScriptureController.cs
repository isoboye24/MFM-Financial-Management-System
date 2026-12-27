using MFMFMS.API.DTOs.Scripture;
using MFMFMS.Application.Features.Scripture.Commands.CreateScripture;
using MFMFMS.Application.Features.Scripture.Queries.GetScripture;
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
    }
}
