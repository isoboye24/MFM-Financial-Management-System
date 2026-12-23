using MFMFMS.API.DTOs.MeetingCategories;
using MFMFMS.API.Utilities;
using MFMFMS.Application.Features.MeetingCategories.Commands.CreateMeetingCategories;
using MFMFMS.Application.Features.MeetingCategories.Commands.DeleteMeetingCategory;
using MFMFMS.Application.Features.MeetingCategories.Commands.PermanentDeleteMeetingCategory;
using MFMFMS.Application.Features.MeetingCategories.Commands.RestoreMeetingCategory;
using MFMFMS.Application.Features.MeetingCategories.Commands.UpdateMeetingCategory;
using MFMFMS.Application.Features.MeetingCategories.Queries.GetDeletedMeetingCategoryLists;
using MFMFMS.Application.Features.MeetingCategories.Queries.GetMeetingCategoryDetail;
using MFMFMS.Application.Features.MeetingCategories.Queries.GetMeetingCategoryExist;
using MFMFMS.Application.Features.MeetingCategories.Queries.GetMeetingCategoryLists;
using MFMFMS.Application.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace MFMFMS.API.Controllers
{
    [ApiController]
    [Route("api/meeting-categories")]
    public class MeetingCategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public MeetingCategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMeetingCategoryDTO createMeetingCategoryDTO)
        {           
            var command = new CreateMeetingCategoryCommand
            {
                Name = createMeetingCategoryDTO.Name,
            };
            await _mediator.Send(command);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<List<MeetingCategoryListDTO>>> GetAll([FromQuery] GetMeetingCategoryListQuery query)
        {
            var result = await _mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Items;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MeetingCategoryDetailDTO>> GetById(Guid id)
        {
            var query = new GetMeetingCategoryDetailQuery { Id = id };
            return await _mediator.Send(query);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateMeetingCategoryDTO updateMeetingCategoryDTO)
        {
            var command = new UpdateMeetingCategoryCommand
            {
                Id = id,
                Name = updateMeetingCategoryDTO.Name,
            };

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteMeetingCategoryCommand { Id = id });
            return NoContent();
        }

        [HttpGet("deleted")]
        public async Task<ActionResult<List<DeletedMeetingCategoryListsDTO>>> GetDeleted([FromQuery] GetDeletedMeetingCategoryQuery query)
        {
            var result = await _mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Items;
        }

        [HttpPut("{id}/restore")]
        public async Task<IActionResult> Restore(Guid id)
        {
            await _mediator.Send(new RestoreMeetingCategoryCommand
            {
                Id = id
            });

            return NoContent();
        }

        [HttpDelete("{id}/permanent")]
        public async Task<IActionResult> DeletePermanently(Guid id)
        {
            await _mediator.Send(new PermanentDeleteMeetingCategoryCommand { Id = id });
            return NoContent();
        }

        [HttpGet("exists")]
        public async Task<ActionResult<bool>> Exists([FromQuery] MeetingCategoryExistQuery query)
        {
            var result = await _mediator.Send(query);

            return result;
        }
    }
}
