using System.ComponentModel.DataAnnotations;

namespace MFMFMS.API.DTOs.Scripture
{
    public class CreateScriptureDTO
    {
        public required string ScriptureText { get; set; }

        public required string ScriptureReference { get; set; }
    }
}
