using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureLists;
using MFMFMS.Application.Features.Meetings.Queries.GetMeetingLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.Meetings.Queries.SearchMeeting
{
    public class SearchMeetingsQueryHandler : IRequestHandler<SearchMeetingsQuery, PaginatedDTO<MeetingListsDTO>>
    {
        private readonly IMeetingRepository _repository;

        public SearchMeetingsQueryHandler(IMeetingRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedDTO<MeetingListsDTO>> Handle(SearchMeetingsQuery request)
        {
            var (items, totalCount) = await _repository.Search(request.SearchTerm, request.Page, request.RecordsPerPage);

            var meetingList = items.Select(x => x.ToDTO()).ToList();

            return new PaginatedDTO<MeetingListsDTO>
            {
                Items = meetingList,
                TotalAmountOfRecords = totalCount
            };
        }
    }
}
