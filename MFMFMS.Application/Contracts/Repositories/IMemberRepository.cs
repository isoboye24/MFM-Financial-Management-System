using MFMFMS.Application.Features.Members.Queries.GetDeletedMemberLists;
using MFMFMS.Application.Features.Members.Queries.GetMemberLists;
using MFMFMS.Application.Features.Members.Queries.GetTotalMemberStatistics;
using MFMFMS.Domain.Entities;

namespace MFMFMS.Application.Contracts.Repositories
{
    public interface IMemberRepository : IRepository<Member>
    {
        Task<bool> Exists(string FirstName, string LastName, string PhoneNumber, bool isDeleted = false, Guid? excludeId = null);
        Task<IEnumerable<Member>> GetFiltered(MembersFilterDTO filter);
        Task<IEnumerable<Member>> GetDeletedFiltered(DeletedMembersFilterDTO filter);
        Task<Member?> GetMemberDetail(Guid id);

        Task<TotalMemberStatisticsDTO> GetTotalMemberStatistics();

        Task<bool> IsImagePathInUse(string imagePath);

        Task<(IEnumerable<Member> Items, int TotalCount)> Search(string searchTerm, int page, int recordsPerPage);
    }
}
