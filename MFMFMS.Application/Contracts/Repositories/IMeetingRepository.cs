using MFMFMS.Application.Features.Meetings.Queries.GetDeletedMeetingLists;
using MFMFMS.Application.Features.Meetings.Queries.GetMeetingLists;
using MFMFMS.Application.Features.Meetings.Queries.GetMeetingListsByMonthAndYear;
using MFMFMS.Domain.Entities;

namespace MFMFMS.Application.Contracts.Repositories
{
    public interface IMeetingRepository : IRepository<Meeting>
    {
        Task<bool> Exists(string minister, int year, int month, int day, Guid meetingCategoryId, bool isDeleted = false, Guid? excludeId = null);
        Task<IEnumerable<Meeting>> GetFiltered(MeetingsFilterDTO filter);
        Task<IEnumerable<Meeting>> GetDeletedFiltered(DeletedMeetingsFilterDTO filter);
        Task<IEnumerable<Meeting>> GetFilteredByMonthAndYear(MeetingListsByMonthAndYearFilterDTO filter);

        Task<(IEnumerable<Meeting> Items, int TotalCount)> Search(string searchTerm, int page, int recordsPerPage);
    }
}
