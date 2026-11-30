using MFMFMS.Application.Features.Members.Queries.GetMemberLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.Members.Queries.SearchMembers
{
    public class SearchMembersQuery : IRequest<PaginatedDTO<MemberListsDTO>>
    {
        public string SearchTerm { get; set; } = string.Empty;

        public int Page { get; set; } = 1;

        public int RecordsPerPage { get; set; } = 10;
    }
}
