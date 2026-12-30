using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Categories.Queries.GetCategoryExist
{
    public class GetCategoryExistQueryHandler : IRequestHandler<GetCategoryExistQuery, bool>
    {
        private readonly ICategoryRepository _repository;

        public GetCategoryExistQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(GetCategoryExistQuery request)
        {
            return await _repository.Exists(request.Name.Trim(), isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
