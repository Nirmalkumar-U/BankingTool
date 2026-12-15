using FinPilot.Library.Dto.RequestDto.Wallet;
using FluentValidation;

namespace FinPilot.Api.Validators.WalletValidators
{
    public class CreateWalletRequestObjectValidator : AbstractValidator<CreateWalletRequestObject>
    {
        public CreateWalletRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.Wallet.WalletName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).When(request => request.Request?.Wallet is not null);
            RuleFor(request => request.Request!.Wallet.Amount).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.Wallet is not null);
        }
    }
}
