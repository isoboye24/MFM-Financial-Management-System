using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureExist
{
    public class GetExpenditureExistsQueryHandler : IRequestHandler<GetExpenditureExistsQuery, bool>
    {
        private readonly IExpenditureRepository _repository;

        public GetExpenditureExistsQueryHandler(IExpenditureRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(GetExpenditureExistsQuery request)
        {
            return await _repository.Exists(request.Summary.Trim(), request.Date, isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
