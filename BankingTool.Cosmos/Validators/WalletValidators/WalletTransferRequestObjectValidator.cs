using FinPilot.Library.Dto.RequestDto.Wallet;
using FluentValidation;

namespace FinPilot.Api.Validators.WalletValidators
{
    public class WalletTransferRequestObjectValidator : AbstractValidator<WalletTransferRequestObject>
    {
        public WalletTransferRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull();
            RuleFor(request => request.Request!.Wallet.Id).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.Wallet is not null);
            RuleFor(request => request.Request!.WalletTransaction.Amount).Cascade(CascadeMode.Stop).GreaterThan(0).When(request => request.Request?.WalletTransaction is not null);
            RuleFor(request => request.Request!.WalletTransaction.Description).Cascade(CascadeMode.Stop).MaximumLength(150).When(request => request.Request?.WalletTransaction is not null);
            RuleFor(request => request.Request!.WalletTransaction.TransactionTag).Cascade(CascadeMode.Stop).IsInEnum().When(request => request.Request?.WalletTransaction is not null);
            RuleFor(request => request.Request!.WalletTransaction.TransactionDate).Cascade(CascadeMode.Stop).NotEmpty().When(request => request.Request?.WalletTransaction is not null);
        }
    }
}
