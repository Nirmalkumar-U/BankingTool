using FinPilot.Library.Dto.RequestDto.User;
using FluentValidation;

namespace FinPilot.Api.Validators.UserValidators
{
    public class CreateTokenRequestObjectValidator : AbstractValidator<CreateTokenRequestObject>
    {
        public CreateTokenRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.User.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.User is not null);
            RuleFor(request => request.Request!.Role.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.Role is not null);
        }
    }
}
