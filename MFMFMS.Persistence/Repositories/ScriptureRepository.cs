using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Domain.Entities;

namespace MFMFMS.Persistence.Repositories
{
    public class ScriptureRepository : Repository<Scripture>, IScriptureRepository
    {
        private readonly MFMFMSDBContext _db;
        public ScriptureRepository(MFMFMSDBContext db) : base(db)
        {
            _db = db;
        }


    }
}
