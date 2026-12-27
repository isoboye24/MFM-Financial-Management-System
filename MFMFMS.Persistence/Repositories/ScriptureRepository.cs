using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MFMFMS.Persistence.Repositories
{
    public class ScriptureRepository : Repository<Scripture>, IScriptureRepository
    {
        private readonly MFMFMSDBContext _db;
        public ScriptureRepository(MFMFMSDBContext db) : base(db)
        {
            _db = db;
        }

        public async Task<Scripture?> GetFirst()
        {
            return await _db.Scriptures
                        .AsNoTracking()
                        .OrderBy(x => x.CreationTime)
                        .FirstOrDefaultAsync();
        }
    }
}
