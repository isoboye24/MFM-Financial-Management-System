using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Positions.Queries.GetPositionExist
{
    public class PositionExistQuery : IRequest<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid? ExcludeId { get; set; }
    }
}
