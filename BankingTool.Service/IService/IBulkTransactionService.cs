using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.BulkTransaction;

namespace FinFlow.Service.IService
{
    public interface IBulkTransactionService
    {
        Task<ResponseDto<bool>> BulkTransaction(BulkTransactionRequestObject model);
        Task<ResponseDto<bool>> GetBulkTransactionInitialLoad();
    }
}
