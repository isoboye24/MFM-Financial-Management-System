using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Queries.GetScriptureExist
{
    public class ScriptureExistQueryHandler : IRequestHandler<ScriptureExistQuery, bool>
    {
        private readonly IScriptureRepository _repository;

        public ScriptureExistQueryHandler(IScriptureRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(ScriptureExistQuery request)
        {
            return await _repository.Exists();
        }
    }
}
