using FinPilot.Library.Dto.RequestDto.User;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IUserDomain
    {
        Task<HttpResponseMessage> Login(LoginRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> CreateToken(CreateTokenRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetUserInitialLoad(GetUserInitialLoadRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetCityDropDownListByStateId(GetCityListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveUser(SaveUserRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetUserList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> Test(int userId, CancellationToken cancellationToken = default);
    }

    public class UserDomain(IUserService userService) : IUserDomain
    {
        private readonly IUserService _userService = userService;

        public async Task<HttpResponseMessage> Login(LoginRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _userService.Login(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> CreateToken(CreateTokenRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _userService.CreateToken(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetUserInitialLoad(GetUserInitialLoadRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _userService.GetUserInitialLoad(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetCityDropDownListByStateId(GetCityListRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _userService.GetCityDropDownListByStateId(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> SaveUser(SaveUserRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _userService.SaveUser(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetUserList(CancellationToken cancellationToken = default) 
        { 
            return await _userService.GetUserList(cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> Test(int userId, CancellationToken cancellationToken = default) 
        { 
            return await _userService.Test(userId, cancellationToken).ConfigureAwait(false); 
        }
    }
}
