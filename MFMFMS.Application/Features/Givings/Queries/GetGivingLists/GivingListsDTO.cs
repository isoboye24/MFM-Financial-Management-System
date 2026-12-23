namespace MFMFMS.Application.Features.Givings.Queries.GetGivingLists
{
    public class GivingListsDTO
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public string MessageTitle { get; set; } = string.Empty;

        public Guid MeetingId { get; set; }
        public string Minister { get; set; } = string.Empty;
        public string MeetingCategoryName { get; set; } = string.Empty;
    }
}
