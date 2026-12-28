using MFMFMS.Domain.Entities;

namespace MFMFMS.Application.Contracts.Repositories
{
    public interface IScriptureRepository : IRepository<Scripture>
    {
        Task<bool> Exists();
        Task<Scripture?> GetFirst();
    }
}
