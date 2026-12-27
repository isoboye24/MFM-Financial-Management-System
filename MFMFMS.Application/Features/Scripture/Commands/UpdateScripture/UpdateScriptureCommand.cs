using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Commands.UpdateScripture
{
    public class UpdateScriptureCommand : IRequest
    {
        public required Guid Id { get; set; }
        public required string ScriptureText { get; set; }
        public required string ScriptureReference { get; set; }
    }
}
