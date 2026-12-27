using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Queries.GetScriptureDetail
{
    public class GetScriptureDetailQuery : IRequest<ScriptureDetailDTO>
    {
        public required Guid Id { get; set; }
    }
}
