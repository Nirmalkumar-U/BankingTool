using FinPilot.Library.Dto.RequestDto.Note;
using FluentValidation;

namespace FinPilot.Api.Validators.NoteValidators
{
    public class DeleteNoteRequestNoteValidator : AbstractValidator<DeleteNoteRequestNote>
    {
        public DeleteNoteRequestNoteValidator()
        {
            RuleFor(note => note.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("NoteId is required.");
        }
    }
}
