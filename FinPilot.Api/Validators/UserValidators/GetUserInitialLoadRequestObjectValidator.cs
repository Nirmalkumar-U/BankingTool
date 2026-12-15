using FinPilot.Library.Dto.RequestDto.User;
using FluentValidation;

namespace FinPilot.Api.Validators.UserValidators
{
    public class GetUserInitialLoadRequestObjectValidator : AbstractValidator<GetUserInitialLoadRequestObject>
    {
        public GetUserInitialLoadRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.User.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.User is not null);
        }
    }
}
