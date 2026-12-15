using FinPilot.Library.Dto.RequestDto.Note;
using FluentValidation;

namespace FinPilot.Api.Validators.NoteValidators
{
    public class DeleteNoteRequestValidator : AbstractValidator<DeleteNoteRequest>
    {
        public DeleteNoteRequestValidator()
        {
            RuleFor(request => request.Note)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Note is required.")
                .SetValidator(new DeleteNoteRequestNoteValidator());
        }
    }
}
