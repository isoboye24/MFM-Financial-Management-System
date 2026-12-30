using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.GetFinancialSummaryMonthlyReportLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.SearchReports
{
    public class SearchReportsQueryHandler : IRequestHandler<SearchReportsQuery, PaginatedDTO<FinancialSummaryMonthlyReportListsDTO>>
    {
        private readonly IFinancialSummaryMonthlyReportRepository _repository;

        public SearchReportsQueryHandler(IFinancialSummaryMonthlyReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedDTO<FinancialSummaryMonthlyReportListsDTO>> Handle(SearchReportsQuery request)
        {
            var (items, totalCount) = await _repository.Search(request.SearchTerm, request.Page, request.RecordsPerPage);

            var reportList = items.Select(x => x.ToDTO()).ToList();

            return new PaginatedDTO<FinancialSummaryMonthlyReportListsDTO>
            {
                Items = reportList,
                TotalAmountOfRecords = totalCount
            };
        }
    }
}
