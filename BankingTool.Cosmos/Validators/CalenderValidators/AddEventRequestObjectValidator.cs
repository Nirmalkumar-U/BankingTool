using FinPilot.Library.Dto.RequestDto.Calender;
using FluentValidation;

namespace FinPilot.Api.Validators.CalenderValidators
{
    public class AddEventRequestObjectValidator : AbstractValidator<AddEventRequestObject>
    {
        public AddEventRequestObjectValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.")
                .SetValidator(new AddEventRequestValidator());
        }
    }
}
