using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Features.Meetings.Queries.GetDeletedMeetingLists;
using MFMFMS.Application.Features.Meetings.Queries.GetMeetingLists;
using MFMFMS.Application.Features.Meetings.Queries.GetMeetingListsByMonthAndYear;
using MFMFMS.Domain.Entities;
using MFMFMS.Persistence.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace MFMFMS.Persistence.Repositories
{
    public class MeetingRepository : Repository<Meeting>, IMeetingRepository
    {
        private readonly MFMFMSDBContext _db;
        public MeetingRepository(MFMFMSDBContext db) : base(db)
        {
            _db = db;
        }

        public async Task<bool> Exists(string minister, int year, int month, int day, Guid meetingCategoryId, bool isDeleted = false, Guid? excludeId = null)
        {
            minister = minister.Trim().ToLower();

            var query = _db.Meetings.Where(x => x.Minister.ToLower() == minister && x.Date.Year == year && x.Date.Month == month && x.Date.Day == day 
            && x.MeetingCategoryId == meetingCategoryId && x.IsDeleted == isDeleted);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            var exists = await query.AnyAsync();

            if (exists)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<IEnumerable<Meeting>> GetDeletedFiltered(DeletedMeetingsFilterDTO filter)
        {
            var query = _db.Meetings.Where(x => x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.MessageTitle))
            {
                query = query.Where(p => p.MessageTitle.Contains(filter.MessageTitle));
            }

            return await query
                .Include(x => x.MeetingCategory)
                .OrderByDescending(x => x.Date)
                .Paginate(filter.Page, filter.RecordsPerPage)
                .ToListAsync();
        }

        public async Task<IEnumerable<Meeting>> GetFiltered(MeetingsFilterDTO filter)
        {
            var query = _db.Meetings.Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.MessageTitle))
            {
                query = query.Where(p => p.MessageTitle.Contains(filter.MessageTitle));
            }

            return await query
                .Include(x => x.MeetingCategory)
                .OrderByDescending(x => x.Date)
                .Paginate(filter.Page, filter.RecordsPerPage)
                .ToListAsync();
        }

        public async Task<IEnumerable<Meeting>> GetFilteredByMonthAndYear(MeetingListsByMonthAndYearFilterDTO filter)
        {
            var query = _db.Meetings.Where(x => !x.IsDeleted).AsQueryable();

            if (filter.Month.HasValue)
            {
                query = query.Where(x =>
                    x.Date.Month == filter.Month.Value);
            }

            if (filter.Year.HasValue)
            {
                query = query.Where(x =>
                    x.Date.Year == filter.Year.Value);
            }

            return await query
                .Include(x => x.MeetingCategory)
                .OrderByDescending(x => x.Date)
                .Paginate(filter.Page, filter.RecordsPerPage)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Meeting> Items, int TotalCount)> Search(
    string searchTerm, int page, int recordsPerPage)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (recordsPerPage < 1)
                throw new ArgumentOutOfRangeException(nameof(recordsPerPage));

            var query = _db.Meetings
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                var isAttendance = int.TryParse(searchTerm, out var attendance);

                var year = 0;
                var isYear = searchTerm.Length == 4 &&
                             int.TryParse(searchTerm, out year) &&
                             year >= 1 && year <= 9999;

                var dateFormats = new[]
                {
            "yyyy-MM-dd",
            "dd.MM.yyyy",
            "d.M.yyyy",
            "MM/dd/yyyy"
        };

                var isDate = DateTime.TryParseExact(
                    searchTerm,
                    dateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date);

                query = query.Where(x =>
                    x.MessageTitle.Contains(searchTerm) ||
                    (x.Summary != null && x.Summary.Contains(searchTerm)) ||
                    x.Minister.Contains(searchTerm) ||

                    (x.MeetingCategory != null &&
                     x.MeetingCategory.Name.Contains(searchTerm)) ||

                    (isAttendance &&
                        (x.NoOfMaleAttendance == attendance ||
                         x.NoOfFemaleAttendance == attendance ||
                         x.NoOfChildrenAttendance == attendance)) ||

                    (isYear && x.Date.Year == year) ||

                    (isDate &&
                        x.Date >= date.Date &&
                        x.Date < date.Date.AddDays(1))
                );
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(x => x.MeetingCategory)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * recordsPerPage)
                .Take(recordsPerPage)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
