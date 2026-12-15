using FinPilot.Library.Dto.InternalDto;
using FluentValidation;

namespace FinPilot.Api.Validators.CalenderValidators
{
    public class CalendarEventDtoValidator : AbstractValidator<CalendarEventDto>
    {
        public CalendarEventDtoValidator()
        {
            RuleFor(calendarEvent => calendarEvent.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(calendarEvent => calendarEvent.Description)
                .Cascade(CascadeMode.Stop)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(calendarEvent => calendarEvent.EventType)
                .Cascade(CascadeMode.Stop)
                .IsInEnum().WithMessage("EventType is not valid.");

            RuleFor(calendarEvent => calendarEvent.StartDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("StartDateTime is required.");

            RuleFor(calendarEvent => calendarEvent.IsAllDay)
                .Cascade(CascadeMode.Stop)
                .NotNull();
        }
    }
}
