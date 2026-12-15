using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Dto.RequestDto.Wallet;
using FluentValidation;

namespace FinPilot.Api.Validators.WalletValidators
{
    public class GetWalletTransactionListRequestObjectValidator : AbstractValidator<GetWalletTransactionListRequestObject>
    {
        public GetWalletTransactionListRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.Wallet.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.Wallet is not null);
        }
    }
}
