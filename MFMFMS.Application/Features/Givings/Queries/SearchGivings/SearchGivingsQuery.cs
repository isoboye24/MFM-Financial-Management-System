using MFMFMS.Application.Features.Givings.Queries.GetGivingLists;
using MFMFMS.Application.Utilities;
using MFMFMS.Application.Utilities.Common;

namespace MFMFMS.Application.Features.Givings.Queries.SearchGivings
{
    public class SearchGivingsQuery : IRequest<PaginatedDTO<GivingListsDTO>>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int RecordsPerPage { get; set; } = 10;
    }
}
