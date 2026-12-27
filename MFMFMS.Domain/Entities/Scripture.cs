using MFMFMS.Domain.Exceptions;

namespace MFMFMS.Domain.Entities
{
    public class Scripture : SoftDeletableEntity
    {
        public string ScriptureText { get; private set; } = string.Empty;
        public string ScriptureReference { get; private set; } = string.Empty;

        public Scripture(string scriptureText, string scriptureReference)
        {
            ValidateScripture(scriptureText);
            ValidateScriptureReference(scriptureReference);

            ScriptureText = scriptureText;
            ScriptureReference = scriptureReference;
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
       
        public void UpdateScriptureReference(string scriptureReference)
        {
            ValidateScriptureReference(scriptureReference);
            ScriptureReference = scriptureReference;
        }

        private static void ValidateScriptureReference(string scriptureReference)
        {
            if (string.IsNullOrWhiteSpace(scriptureReference))
            {
                throw new BusinessRuleException("Scripture reference is required.");
            }
        }
    }
}
