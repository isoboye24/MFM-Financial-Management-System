using MFMFMS.Application.Features.Meetings.Queries.GetMeetingLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.Meetings.Queries.SearchMeeting
{
    public class SearchMeetingsQuery : IRequest<PaginatedDTO<MeetingListsDTO>>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int RecordsPerPage { get; set; } = 10;
    }
}
