using FluentValidation;

namespace MFMFMS.Application.Features.Scripture.Commands.UpdateScripture
{
    public class UpdateScriptureCommandValidator : AbstractValidator<UpdateScriptureCommand>
    {
        public UpdateScriptureCommandValidator()
        {
            RuleFor(p => p.ScriptureText).NotEmpty().WithMessage("The field {PropertyName} is required.");
            RuleFor(p => p.ScriptureReference).NotEmpty().WithMessage("The field {PropertyName} is required.");
        }
    }
}
