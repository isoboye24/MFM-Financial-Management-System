using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Commands.CreateScripture
{
    public class CreateScriptureCommand : IRequest<Guid>
    {
        public required string ScriptureText { get; set; }
        public required string ScriptureReference { get; set; }
    }
}
