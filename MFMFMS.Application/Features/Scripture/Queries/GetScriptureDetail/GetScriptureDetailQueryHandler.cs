using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Exceptions;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Queries.GetScriptureDetail
{
    public class GetScriptureDetailQueryHandler : IRequestHandler<GetScriptureDetailQuery, ScriptureDetailDTO>
    {
        private readonly IScriptureRepository _repository;

        public GetScriptureDetailQueryHandler(IScriptureRepository repository)
        {
            _repository = repository;
        }

        public async Task<ScriptureDetailDTO> Handle(GetScriptureDetailQuery request)
        {
            var scripture = await _repository.GetById(request.Id);

            if (scripture is null)
            {
                throw new NotFoundException("Scripture is not found");
            }

            return scripture.ToDTO();
        }
    }
}
