using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.MeetingCategories.Queries.GetMeetingCategoryExist
{
    public class MeetingCategoryExistQueryHandler : IRequestHandler<MeetingCategoryExistQuery, bool>
    {
        private readonly IMeetingCategoryRepository _repository;

        public MeetingCategoryExistQueryHandler(IMeetingCategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(MeetingCategoryExistQuery request)
        {
            return await _repository.Exists(request.Name);
        }
    }
}
