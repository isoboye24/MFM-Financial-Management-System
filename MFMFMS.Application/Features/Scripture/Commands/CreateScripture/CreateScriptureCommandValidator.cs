using FluentValidation;

namespace MFMFMS.Application.Features.Scripture.Commands.CreateScripture
{
    public class CreateScriptureCommandValidator : AbstractValidator<CreateScriptureCommand>
    {
        public CreateScriptureCommandValidator()
        {
            RuleFor(p => p.ScriptureText).NotEmpty().WithMessage("The field {PropertyName} is required.");
            RuleFor(p => p.ScriptureReference).NotEmpty().WithMessage("The field {PropertyName} is required.");
        }
    }
}
