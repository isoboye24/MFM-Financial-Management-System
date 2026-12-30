using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Givings.Queries.GetGivingExist
{
    public class GivingExistQuery : IRequest<bool>
    {
        public Guid MeetingId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid? ExcludeId { get; set; }
    }
}
