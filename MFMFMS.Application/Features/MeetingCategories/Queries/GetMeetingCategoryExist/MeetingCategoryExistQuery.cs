using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.MeetingCategories.Queries.GetMeetingCategoryExist
{
    public class MeetingCategoryExistQuery : IRequest<bool>
    {
        public string Name { get; set; } = string.Empty;
    }
}
