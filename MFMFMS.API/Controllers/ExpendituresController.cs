using MFMFMS.API.DTOs.Expenditures;
using MFMFMS.API.Utilities;
using MFMFMS.Application.Features.Expenditures.Commands.CreateExpenditures;
using MFMFMS.Application.Features.Expenditures.Commands.DeleteExpenditure;
using MFMFMS.Application.Features.Expenditures.Commands.PermanentDeleteExpenditure;
using MFMFMS.Application.Features.Expenditures.Commands.RestoreExpenditure;
using MFMFMS.Application.Features.Expenditures.Commands.UpdateExpenditure;
using MFMFMS.Application.Features.Expenditures.Queries.GetAnnualExpenditureStatistics;
using MFMFMS.Application.Features.Expenditures.Queries.GetDeletedExpenditureLists;
using MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureDetail;
using MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureExist;
using MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureLists;
using MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureListsByMonthAndYear;
using MFMFMS.Application.Features.Expenditures.Queries.GetMonthlyExpendituresStatistics;
using MFMFMS.Application.Features.Expenditures.Queries.GetTotalExpenditureStatistics;
using MFMFMS.Application.Features.Expenditures.Queries.SearchExpenditures;
using MFMFMS.Application.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace MFMFMS.API.Controllers
{
    [ApiController]
    [Route("api/expenditures")]
    public class ExpendituresController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ExpendituresController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExpenditureDTO createExpenditureDTO)
        {
            var command = new CreateExpenditureCommand
            {
                Amount = createExpenditureDTO.Amount,
                Summary = createExpenditureDTO.Summary,
                Date = createExpenditureDTO.Date
            };
            await _mediator.Send(command);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<List<ExpenditureListDTO>>> GetAll([FromQuery] GetExpenditureListsQuery query)
        {
            var result = await _mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Items;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenditureDetailDTO>> GetById(Guid id)
        {
            var query = new GetExpenditureDetailQuery { Id = id };
            return await _mediator.Send(query);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateExpenditureDTO updateExpenditureDTO)
        {
            var command = new UpdateExpenditureCommand
            {
                Id = id,
                Amount = updateExpenditureDTO.Amount,
                Summary = updateExpenditureDTO.Summary,
                Date = updateExpenditureDTO.Date,
            };

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteExpenditureCommand { Id = id });
            return NoContent();
        }

        [HttpGet("deleted")]
        public async Task<ActionResult<List<DeletedExpenditureListDTO>>> GetDeleted([FromQuery] GetDeletedExpendituresListQuery query)
        {
            var result = await _mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Items;
        }

        [HttpPut("{id}/restore")]
        public async Task<IActionResult> Restore(Guid id)
        {
            await _mediator.Send(new RestoreExpenditureCommand
            {
                Id = id
            });

            return NoContent();
        }

        [HttpDelete("{id}/permanent")]
        public async Task<IActionResult> DeletePermanently(Guid id)
        {
            await _mediator.Send(new PermanentDeleteExpenditureCommand { Id = id });
            return NoContent();
        }

        [HttpGet("by-month-year")]
        public async Task<ActionResult<List<ExpenditureListsByMonthAndYearDTO>>> GetByMonthAndYear([FromQuery] GetExpenditureListsByMonthAndYearDTOQuery query)
        {
            var result = await _mediator.Send(query);

            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);

            return result.Items;
        }

        [HttpGet("total/statistics")]
        public async Task<ActionResult<TotalExpendituresStatisticsDTO>> GetTotalStatistics([FromQuery] GetTotalExpendituresStatisticsQuery query)
        {
            return await _mediator.Send(query);
        }

        [HttpGet("annual/statistics")]
        public async Task<ActionResult<AnnualExpendituresStatisticsDTO>> GetAnnualStatistics([FromQuery] GetAnnualExpendituresStatisticsQuery query)
        {
            return await _mediator.Send(query);
        }

        [HttpGet("monthly/statistics")]
        public async Task<ActionResult<MonthlyExpendituresStatisticsDTO>> GetMonthlyStatistics([FromQuery] GetMonthlyExpendituresStatisticsQuery query)
        {
            return await _mediator.Send(query);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<ExpenditureListDTO>>> Search([FromQuery] SearchExpendituresQuery query)
        {
            var result = await _mediator.Send(query);

            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);

            return result.Items;
        }

        [HttpGet("exists")]
        public async Task<ActionResult<bool>> Exists([FromQuery] GetExpenditureExistsQuery query)
        {
            var result = await _mediator.Send(query);

            return result;
        }
    }
}
