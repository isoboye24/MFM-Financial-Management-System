using MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.GetFinancialSummaryMonthlyReportLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.SearchReports
{
    public class SearchReportsQuery : IRequest<PaginatedDTO<FinancialSummaryMonthlyReportListsDTO>>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int RecordsPerPage { get; set; } = 10;
    }
}
