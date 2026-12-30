using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Expenditures.Queries.GetExpenditureExist
{
    public class GetExpenditureExistsQuery : IRequest<bool>
    {
        public string Summary { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public Guid? ExcludeId { get; set; }
    }
}
