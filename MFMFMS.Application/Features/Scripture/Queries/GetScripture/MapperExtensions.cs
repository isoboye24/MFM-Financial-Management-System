namespace MFMFMS.Application.Features.Scripture.Queries.GetScripture
{
    internal static class MapperExtensions
    {       
        internal static ScriptureDTO ToDTO(this Domain.Entities.Scripture scripture)
        {
            return new ScriptureDTO
            {
                Id = scripture.Id,
                ScriptureText = scripture.ScriptureText,
                ScriptureReference = scripture.ScriptureReference
            };
        }
    }
}
