using FinPilot.Library.Dto.RequestDto.User;
using FluentValidation;

namespace FinPilot.Api.Validators.UserValidators
{
    public class GetCityListRequestObjectValidator : AbstractValidator<GetCityListRequestObject>
    {
        public GetCityListRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.State.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.State is not null);
        }
    }
}
