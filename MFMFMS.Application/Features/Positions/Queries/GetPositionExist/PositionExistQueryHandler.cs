using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Positions.Queries.GetPositionExist
{
    public class PositionExistQueryHandler : IRequestHandler<PositionExistQuery, bool>
    {
        private readonly IPositionRepository _repository;

        public PositionExistQueryHandler(IPositionRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(PositionExistQuery request)
        {
            return await _repository.Exists(request.Name, isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
