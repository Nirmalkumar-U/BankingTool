using FinPilot.Library.Service;
using FinPilot.Library.Dto.RequestDto.User;
using FinPilot.Library.Dto.Response;
using FinFlow.Service;
using FinFlow.Service.IService;
using FinFlow.Api.ValidationRuleBuilder;
using LazyCache;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Dto.BaseDto;
using IUserService = FinFlow.Service.IUserService;

namespace FinFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]

    public class UserController(IEncriptDecriptService encriptDecriptService, FinFlow.Service.IUserService userService,
        IValidatorService validatorService, ICacheProvider cacheProvider, IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration) : HandleRequest(validatorService, cacheProvider, httpContextAccessor)
    {
        private readonly IEncriptDecriptService _encriptDecriptService = encriptDecriptService;
        private readonly FinFlow.Service.IUserService _userService = userService;
        private readonly string _encryptionKey = configuration["AppSettings:EncryptionKey"]
            ?? throw new InvalidOperationException("AppSettings:EncryptionKey is not configured.");

        [HttpGet]
        public IActionResult GetEncriptedString(string word)
        {
            var result = _encriptDecriptService.EncryptData(word, _encryptionKey);
            return new OkObjectResult(result);
        }
        [HttpGet]
        public IActionResult GetDecriptedString(string word)
        {
            var result = _encriptDecriptService.DecryptData(word, _encryptionKey);
            return new OkObjectResult(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseDto<LoggedInUserResponse>), 200)]
        [ProducesResponseType(typeof(ResponseDto<LoggedInUserResponse>), 400)]
        public async Task<IActionResult> Login(LoginRequestObject model)
        {
            return await HandleRequestAsync<LoginRequestObject, LoggedInUserResponse>(
                model,
                ValidationRules.LoginRequestRules,
                () => _userService.Login(model.Request.User.Email, model.Request.User.Password)
            );
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseDto<TokenResponse>), 200)]
        [ProducesResponseType(typeof(ResponseDto<TokenResponse>), 400)]
        public async Task<IActionResult> CreateToken(CreateTokenRequestObject model)
        {
            return await HandleRequestAsync<CreateTokenRequestObject, TokenResponse>(
                model,
                ValidationRules.CreateTokenRequestRules,
                () => _userService.CreateToken(model.Request.User, model.Request.Role.Id)
            );
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ResponseDto<UserInitialLoadResponse>), 200)]
        [ProducesResponseType(typeof(ResponseDto<UserInitialLoadResponse>), 400)]
        public async Task<IActionResult> GetUserInitialLoad(GetUserInitialLoadRequestObject model)
        {
            return await HandleRequestAsync<GetUserInitialLoadRequestObject, UserInitialLoadResponse>(
                model,
                ValidationRules.GetUserInitialLoadRequestRules,
                () => _userService.GetUserInitialLoad(model.Request.User.Id),
                true
            );
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ResponseDto<bool>), 200)]
        [ProducesResponseType(typeof(ResponseDto<bool>), 400)]
        public async Task<IActionResult> GetCityDropDownListByStateId(GetCityListRequestObject model)
        {
            return await HandleRequestAsync<GetCityListRequestObject, bool>(
                model,
                ValidationRules.GetCityListRequestRules,
                () => _userService.GetCityDropDownListByStateId(model.Request.State.Id),
                true
            );
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ResponseDto<int?>), 200)]
        [ProducesResponseType(typeof(ResponseDto<int?>), 400)]
        public async Task<IActionResult> SaveUser(SaveUserRequestObject model)
        {
            return await HandleRequestAsync<SaveUserRequestObject, int?>(
                model,
                ValidationRules.SaveUserRequestRules,
                () => _userService.InsertUser(model)
            );
        }
        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ResponseDto<List<UserListResponse>>), 200)]
        [ProducesResponseType(typeof(ResponseDto<List<UserListResponse>>), 400)]
        public async Task<IActionResult> GetUserList()
        {
            return await HandleRequestAsync<int?, List<UserListResponse>>(
                null,
                null,
                _userService.GetUserList,
                true
            );
        }
        [HttpGet]
        public async Task<IActionResult> Test(int userId)
        {
            var Result = await _userService.Test(userId);
            return new OkObjectResult(Result);
        }
    }
}
