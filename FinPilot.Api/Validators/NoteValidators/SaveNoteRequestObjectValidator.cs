using FinPilot.Library.Dto.RequestDto.Note;
using FluentValidation;

namespace FinPilot.Api.Validators.NoteValidators
{
    public class SaveNoteRequestObjectValidator : AbstractValidator<SaveNoteRequestObject>
    {
        public SaveNoteRequestObjectValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.")
                .SetValidator(new SaveNoteRequestValidator());
        }
    }
}
