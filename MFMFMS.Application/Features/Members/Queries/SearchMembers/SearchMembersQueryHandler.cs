using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Features.Members.Queries.GetMemberLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.Members.Queries.SearchMembers
{
    public class SearchMembersQueryHandler : IRequestHandler<SearchMembersQuery, PaginatedDTO<MemberListsDTO>>
    {
        private readonly IMemberRepository _repository;

        public SearchMembersQueryHandler(IMemberRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedDTO<MemberListsDTO>> Handle(SearchMembersQuery request)
        {
            var (items, totalCount) = await _repository.Search(request.SearchTerm, request.Page, request.RecordsPerPage);

            var memberList = items.Select(x => x.ToDTO()).ToList();

            return new PaginatedDTO<MemberListsDTO>
            {
                Items = memberList,
                TotalAmountOfRecords = totalCount
            };
        }

    }
}
