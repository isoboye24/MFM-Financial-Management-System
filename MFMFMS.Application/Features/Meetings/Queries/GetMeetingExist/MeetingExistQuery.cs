using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Meetings.Queries.GetMeetingExist
{
    public class MeetingExistQuery : IRequest<bool>
    {
        public string Minister { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public Guid MeetingCategoryId { get; set; }
        public Guid? ExcludeId { get; set; }
    }
}
