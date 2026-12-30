using MFMFMS.Application.Features.Positions.Queries.GetDeletedPositionLists;
using MFMFMS.Application.Features.Positions.Queries.GetPositionLists;
using MFMFMS.Domain.Entities;

namespace MFMFMS.Application.Contracts.Repositories
{
    public interface IPositionRepository : IRepository<Position>
    {
        Task<bool> Exists(string name, bool isDeleted = false, Guid? excludeId = null);
        Task<IEnumerable<Position>> GetFiltered(PositionFilterDTO filter);

        Task<IEnumerable<Position>> GetDeletedFiltered(DeletedPositionsFilterDTO filter);
    }
}
