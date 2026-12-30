using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Members.Queries.GetMemberExist
{
    public class MemberExistQuery : IRequest<bool>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Guid? ExcludeId { get; set; }
    }
}
