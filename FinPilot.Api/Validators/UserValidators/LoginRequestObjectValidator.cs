using FinPilot.Library.Dto.RequestDto.User;
using FluentValidation;

namespace FinPilot.Api.Validators.UserValidators
{
    public class LoginRequestObjectValidator : AbstractValidator<LoginRequestObject>
    {
        public LoginRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.User.Email).Cascade(CascadeMode.Stop).NotEmpty().EmailAddress().When(request => request.Request?.User is not null);
            RuleFor(request => request.Request!.User.Password).Cascade(CascadeMode.Stop).NotEmpty().When(request => request.Request?.User is not null);
        }
    }
}
