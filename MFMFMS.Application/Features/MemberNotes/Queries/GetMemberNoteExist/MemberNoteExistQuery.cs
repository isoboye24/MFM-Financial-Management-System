using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.MemberNotes.Queries.GetMemberNoteExist
{
    public class MemberNoteExistQuery : IRequest<bool>
    {
        public string NoteTitle { get; set; } = string.Empty;
        public Guid MemberId { get; set; }
        public Guid? ExcludeId { get; set; }
    }
}
