using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Members.Queries.GetMemberExist
{
    public class MemberExistQueryHandler : IRequestHandler<MemberExistQuery, bool>
    {
        private readonly IMemberRepository _repository;

        public MemberExistQueryHandler(IMemberRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(MemberExistQuery request)
        {
            return await _repository.Exists(request.FirstName, request.LastName, request.PhoneNumber, isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
