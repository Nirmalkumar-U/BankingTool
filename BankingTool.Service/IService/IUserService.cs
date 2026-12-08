using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.User;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Dto.SPDto;

namespace FinFlow.Service
{
    public interface IUserService
    {
        Task<ResponseDto<LoggedInUserResponse>> Login(string email, string password);
        Task<ResponseDto<TokenResponse>> CreateToken(CreateTokenRequestUser user, int roleId);
        Task<ResponseDto<UserInitialLoadResponse>> GetUserInitialLoad(int? userId);
        Task<ResponseDto<bool>> GetCityDropDownListByStateId(int stateId);
        Task<ResponseDto<List<UserListResponse>>> GetUserList();
        Task<ResponseDto<int?>> InsertUser(SaveUserRequestObject user);
        Task<List<GetActionsByUserIdDto>> Test(int id);
    }
}
