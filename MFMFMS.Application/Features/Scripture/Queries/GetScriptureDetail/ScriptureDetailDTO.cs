namespace MFMFMS.Application.Features.Scripture.Queries.GetScriptureDetail
{
    public class ScriptureDetailDTO
    {
        public required Guid Id { get; set; }
        public required string ScriptureText { get; set; }
        public required string ScriptureReference { get; set; }
    }
}
