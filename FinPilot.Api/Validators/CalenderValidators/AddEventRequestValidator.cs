using FinPilot.Library.Dto.RequestDto.Calender;
using FluentValidation;

namespace FinPilot.Api.Validators.CalenderValidators
{
    public class AddEventRequestValidator : AbstractValidator<AddEventRequest>
    {
        public AddEventRequestValidator()
        {
            RuleFor(request => request.CalendarEvent)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("CalendarEvent is required.")
                .SetValidator(new CalendarEventDtoValidator());
        }
    }
}
