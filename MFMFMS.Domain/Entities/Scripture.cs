using MFMFMS.Domain.Exceptions;

namespace MFMFMS.Domain.Entities
{
    public class Scripture : SoftDeletableEntity
    {
        public string ScriptureText { get; private set; } = string.Empty;

        public Scripture(string scriptureText)
        {
            ValidateScripture(scriptureText);

            ScriptureText = scriptureText;
            Id = Guid.CreateVersion7();
        }

        private Scripture()
        {

        }

        public void UpdateScripture(string scriptureText)
        {
            ValidateScripture(scriptureText);
            ScriptureText = scriptureText;
        }

        private static void ValidateScripture(string scriptureText)
        {
            if (string.IsNullOrWhiteSpace(scriptureText))
            {
                throw new BusinessRuleException("Scripture text is required.");
            }
        }
    }
}
