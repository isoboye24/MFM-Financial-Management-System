using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Commands.PermanentDeleteScripture
{
    public class PermanentDeleteScriptureCommand : IRequest
    {
        public required Guid Id { get; set; }
    }
}
