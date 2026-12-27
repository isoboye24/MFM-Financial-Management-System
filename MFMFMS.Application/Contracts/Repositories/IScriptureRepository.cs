using MFMFMS.Domain.Entities;

namespace MFMFMS.Application.Contracts.Repositories
{
    public interface IScriptureRepository : IRepository<Scripture>
    {
        Task<Scripture?> GetFirst();
    }
}
