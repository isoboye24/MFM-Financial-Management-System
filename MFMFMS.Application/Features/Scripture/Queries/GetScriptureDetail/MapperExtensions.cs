namespace MFMFMS.Application.Features.Scripture.Queries.GetScriptureDetail
{
    internal static class MapperExtensions
    {
        public static ScriptureDetailDTO ToDTO(this Domain.Entities.Scripture scripture)
        {
            return new ScriptureDetailDTO
            {
                Id = scripture.Id,
                ScriptureText = scripture.ScriptureText,
                ScriptureReference = scripture.ScriptureReference
            };
        }
    }
}
