using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.GetFSMonthlyReportExist
{
    public class FSMonthlyReportExistQuery : IRequest<bool>
    {
        public int Year { get; set; }
        public int Month { get; set; }
    }
}
