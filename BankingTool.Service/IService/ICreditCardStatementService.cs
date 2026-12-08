using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.ResponseDto.CreditCard;

namespace FinFlow.Service.IService
{
    public interface ICreditCardStatementService
    {
        Task<ResponseDto<StatementResponseObject>> GetStatementWithDetails(int statementId);
        Task<ResponseDto<StatementResponseListObject>> GetStatementsByCardId(int creditCardId);
    }
}
