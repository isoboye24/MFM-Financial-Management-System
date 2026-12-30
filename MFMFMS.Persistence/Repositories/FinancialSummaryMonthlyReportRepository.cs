using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.GetFinancialSummaryMonthlyReportLists;
using MFMFMS.Domain.Entities;
using MFMFMS.Persistence.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace MFMFMS.Persistence.Repositories
{
    public class FinancialSummaryMonthlyReportRepository : Repository<FinancialSummaryMonthlyReport>, IFinancialSummaryMonthlyReportRepository
    {
        private readonly MFMFMSDBContext _db;
        public FinancialSummaryMonthlyReportRepository(MFMFMSDBContext db) : base(db)
        {
            _db = db;
        }


        public async Task<bool> Exists(int year, int month, bool isDeleted = false)
        {
            var exists = await _db.FinancialSummaryMonthlyReports.Where(x => x.Year == year && x.Month == month && x.IsDeleted == isDeleted).AnyAsync();

            if (exists)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<IEnumerable<FinancialSummaryMonthlyReport>> GetFiltered(FinancialSummaryMonthlyReportFilterDTO filter)
        {
            var query = _db.FinancialSummaryMonthlyReports.Where(x => !x.IsDeleted).AsQueryable();

            return await query
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .Paginate(filter.Page, filter.RecordsPerPage)
                .ToListAsync();
        }


        public async Task<(IEnumerable<FinancialSummaryMonthlyReport> Items, int TotalCount)> Search(
            string searchTerm,
            int page,
            int recordsPerPage)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (recordsPerPage < 1)
                throw new ArgumentOutOfRangeException(nameof(recordsPerPage));

            var query = _db.FinancialSummaryMonthlyReports
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                // Numeric search
                var isInteger = int.TryParse(
                    searchTerm,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var integerValue);

                var isDecimal =
                    decimal.TryParse(
                        searchTerm,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out var decimalValue)
                    ||
                    decimal.TryParse(
                        searchTerm,
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out decimalValue);

                // Date search
                var dateFormats = new[]
                {
            "yyyy-MM-dd",
            "dd.MM.yyyy",
            "d.M.yyyy",
            "MM/dd/yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy"
        };

                var isDate = DateTime.TryParseExact(
                    searchTerm,
                    dateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date);

                // GUID search
                var isGuid = Guid.TryParse(searchTerm, out var id);

                query = query.Where(x =>
                    // ID
                    (isGuid && x.Id == id)

                    // Year and month
                    || (isInteger && (
                        x.Year == integerValue ||
                        x.Month == integerValue
                    ))

                    // Financial amounts
                    || (isDecimal && (
                        x.OpeningBalance == decimalValue ||
                        x.TotalIncome == decimalValue ||
                        x.TotalExpenditure == decimalValue ||
                        x.ClosingBalance == decimalValue
                    ))

                    // Created date
                    || (isDate &&
                        x.CreatedAt >= date.Date &&
                        x.CreatedAt < date.Date.AddDays(1))

                    // Updated date
                    || (isDate &&
                        x.UpdatedAt.HasValue &&
                        x.UpdatedAt.Value >= date.Date &&
                        x.UpdatedAt.Value < date.Date.AddDays(1))
                );
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ThenByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * recordsPerPage)
                .Take(recordsPerPage)
                .ToListAsync();

            return (items, totalCount);
        }

    }
}
