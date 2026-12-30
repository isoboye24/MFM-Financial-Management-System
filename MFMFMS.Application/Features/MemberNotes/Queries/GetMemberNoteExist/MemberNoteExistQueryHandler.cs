using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.MemberNotes.Queries.GetMemberNoteExist
{
    public class MemberNoteExistQueryHandler : IRequestHandler<MemberNoteExistQuery, bool>
    {
        private readonly IMemberNoteRepository _repository;

        public MemberNoteExistQueryHandler(IMemberNoteRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(MemberNoteExistQuery request)
        {
            return await _repository.Exists(request.NoteTitle, request.MemberId, isDeleted: false, excludeId: request.ExcludeId);
        }
    }
}
