using FinPilot.Library.Dto.RequestDto.Note;
using FluentValidation;

namespace FinPilot.Api.Validators.NoteValidators
{
    public class DeleteNoteRequestObjectValidator : AbstractValidator<DeleteNoteRequestObject>
    {
        public DeleteNoteRequestObjectValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.")
                .SetValidator(new DeleteNoteRequestValidator());
        }
    }
}
