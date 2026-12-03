using FinPilot.Library;
using FinPilot.Library.Model;

namespace FinFlow.Repository.IRepository
{
    public interface ICreditCardRepository
    {
        Task<CreditCard> GetCreditCardById(int creditCardId);
        Task<List<CreditCard>> GetActiveCreditCardsByCustomerId();
        Task<int> InsertCreditCard(CreditCard creditCard);
        Task<bool> UpdateCreditLimit(int creditCardId, decimal newLimit);
        Task<bool> UpdateCreditCardStatus(int creditCardId, CreditCardStatus creditCardStatus);
    }
}
