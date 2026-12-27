using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Exceptions;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Queries.GetScripture
{
    public class GetScriptureQueryHandler
        : IRequestHandler<GetScriptureQuery, ScriptureDTO>
    {
        private readonly IScriptureRepository _repository;

        public GetScriptureQueryHandler(IScriptureRepository repository)
        {
            _repository = repository;
        }

        public async Task<ScriptureDTO> Handle(GetScriptureQuery request)
        {
            var scripture = await _repository.GetFirst();

            if (scripture is null)
            {
                throw new NotFoundException("Scripture is not found.");
            }

            return scripture.ToDTO();
        }
    }
}