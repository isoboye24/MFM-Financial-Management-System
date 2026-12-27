namespace MFMFMS.Application.Features.Scripture.Queries.GetScripture
{
    public class ScriptureDTO
    {
        public required Guid Id { get; set; }
        public required string ScriptureText { get; set; }
        public required string ScriptureReference { get; set; }
    }
}
