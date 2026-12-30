using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Meetings.Queries.GetMeetingExist
{
    public class MeetingExistQueryHandler : IRequestHandler<MeetingExistQuery, bool>
    {
        private readonly IMeetingRepository _repository;

        public MeetingExistQueryHandler(IMeetingRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(MeetingExistQuery request)
        {
            return await _repository.Exists(request.Minister, request.Year, request.Month, request.Day, request.MeetingCategoryId, isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
