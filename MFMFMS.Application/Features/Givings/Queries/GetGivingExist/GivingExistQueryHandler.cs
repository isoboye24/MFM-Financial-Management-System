using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Givings.Queries.GetGivingExist
{
    public class GivingExistQueryHandler : IRequestHandler<GivingExistQuery, bool>
    {
        private readonly IGivingRepository _repository;

        public GivingExistQueryHandler(IGivingRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(GivingExistQuery request)
        {
            return await _repository.Exists(request.MeetingId, request.CategoryId, isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
