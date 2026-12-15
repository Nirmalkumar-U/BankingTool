using FinPilot.Library.Dto.RequestDto.Wallet;
using FluentValidation;

namespace FinPilot.Api.Validators.WalletValidators
{
    public class GetWalletBalanceRequestObjectValidator : AbstractValidator<GetWalletBalanceRequestObject>
    {
        public GetWalletBalanceRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.Account.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.Account is not null);
        }
    }
}
