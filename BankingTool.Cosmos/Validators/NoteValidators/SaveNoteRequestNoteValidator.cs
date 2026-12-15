using FinPilot.Library.Dto.RequestDto.Note;
using FluentValidation;

namespace FinPilot.Api.Validators.NoteValidators
{
    public class SaveNoteRequestNoteValidator : AbstractValidator<SaveNoteRequestNote>
    {
        public SaveNoteRequestNoteValidator()
        {
            RuleFor(note => note.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(note => note.Content)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Content is required.")
                .MaximumLength(5000).WithMessage("Content cannot exceed 5000 characters.");
        }
    }
}
