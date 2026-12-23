using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.GetFSMonthlyReportExist
{
    public class FSMonthlyReportExistQueryHandler : IRequestHandler<FSMonthlyReportExistQuery, bool>
    {
        private readonly IFinancialSummaryMonthlyReportRepository _repository;

        public FSMonthlyReportExistQueryHandler(IFinancialSummaryMonthlyReportRepository repository)
        {
            _repository = repository;
        }
        public async Task<bool> Handle(FSMonthlyReportExistQuery request)
        {
            return await _repository.Exists(request.Year, request.Month);
        }
    }
}
