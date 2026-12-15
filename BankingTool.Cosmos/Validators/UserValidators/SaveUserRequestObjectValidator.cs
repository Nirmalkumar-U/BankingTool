using FinPilot.Library.Dto.RequestDto.User;
using FluentValidation;

namespace FinPilot.Api.Validators.UserValidators
{
    public class SaveUserRequestObjectValidator : AbstractValidator<SaveUserRequestObject>
    {
        public SaveUserRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.User.Email).Cascade(CascadeMode.Stop).NotEmpty().EmailAddress().When(request => request.Request?.User is not null);
            RuleFor(request => request.Request!.User.Password).Cascade(CascadeMode.Stop).NotEmpty().When(request => request.Request?.User is not null);
            RuleFor(request => request.Request!.User.FirstName).Cascade(CascadeMode.Stop).NotEmpty().When(request => request.Request?.User is not null);
            RuleFor(request => request.Request!.User.LastName).Cascade(CascadeMode.Stop).NotEmpty().When(request => request.Request?.User is not null);
            RuleFor(request => request.Request!.State.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.State is not null);
            RuleFor(request => request.Request!.City.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.City is not null);
            RuleFor(request => request.Request!.Role.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.Role is not null);
        }
    }
}
