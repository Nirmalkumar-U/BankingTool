using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.MutualFunds;
using FinPilot.Library.Model;

namespace FinFlow.Service.IService
{
    public interface IMutualFundsService
    {
        Task<ResponseDto<List<MutualFundsDto>>> GetAllMutualFundsFromExternal();
        Task<ResponseDto<List<MutualFundsDto>>> GetMutualFundsByCodeFromExternal(List<string> codes);
        Task<ResponseDto<bool>> InsertSchemes(List<string> codes);
        Task<ResponseDto<List<UserInvestmentDto>>> GetAllUserInvestment();
        Task<ResponseDto<bool>> InsertUserInvestment(List<string> codes, decimal installmentAmount);
        Task<ResponseDto<List<MutualFundsDto>>> GetAllMutualFundsInDB();
        Task<ResponseDto<bool>> InsertDailyMutualFundValue();
        Task<ResponseDto<List<UserInvestmentProfileDto>>> GetUserInvestmentProfile();
    }
}
