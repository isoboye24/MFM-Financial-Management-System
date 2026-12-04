using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Documents.Queries.GetDocumentExist
{
    public class GetDocumentExistQueryHandler : IRequestHandler<GetDocumentExistQuery, bool>
    {
        private readonly IDocumentRepository _repository;
        public GetDocumentExistQueryHandler(IDocumentRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(GetDocumentExistQuery request)
        {
            return await _repository.Exists(request.Name.Trim());
        }
    }
}
