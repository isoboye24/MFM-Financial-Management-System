using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Features.Givings.Queries.GetGivingLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.Givings.Queries.SearchGivings
{
    public class SearchGivingsQueryHandler : IRequestHandler<SearchGivingsQuery, PaginatedDTO<GivingListsDTO>>
    {
        private readonly IGivingRepository _repository;

        public SearchGivingsQueryHandler(IGivingRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedDTO<GivingListsDTO>> Handle(SearchGivingsQuery request)
        {
            var (items, totalCount) = await _repository.Search(
                request.SearchTerm,
                request.CategoryName,
                request.Page,
                request.RecordsPerPage);

            var givingList = items.Select(x => x.ToDTO()).ToList();

            return new PaginatedDTO<GivingListsDTO>
            {
                Items = givingList,
                TotalAmountOfRecords = totalCount
            };
        }
    }
}
