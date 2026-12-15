using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.User;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using FinPilot.Library.Service;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class UserController(
        FinPilot.Api.Domain.IUserDomain userDomain,
        IRequestValidationService requestValidationService,
        IEncriptDecriptService encriptDecriptService,
        IConfiguration configuration,
        ILogger<UserController> logger) : ControllerBase
    {
        private readonly IUserDomain _userDomain = userDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly IEncriptDecriptService _encriptDecriptService = encriptDecriptService;
        private readonly ILogger<UserController> _logger = logger;
        private readonly string _encryptionKey = configuration["AppSettings:EncryptionKey"] ?? throw new InvalidOperationException("AppSettings:EncryptionKey is not configured.");

        [HttpGet]
        public IActionResult GetEncriptedString(string word)
        {
            return Ok(_encriptDecriptService.EncryptData(word, _encryptionKey));
        }

        [HttpGet]
        public IActionResult GetDecriptedString(string word)
        {
            return Ok(_encriptDecriptService.DecryptData(word, _encryptionKey));
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<LoggedInUserResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _userDomain.Login(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<LoggedInUserResponse>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<LoggedInUserResponse>(content));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(Login));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(Login) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<TokenResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateToken([FromBody] CreateTokenRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _userDomain.CreateToken(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<TokenResponse>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<TokenResponse>(content));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(CreateToken));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(CreateToken) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<UserInitialLoadResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUserInitialLoad([FromBody] GetUserInitialLoadRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _userDomain.GetUserInitialLoad(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<UserInitialLoadResponse>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<UserInitialLoadResponse>(content));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetUserInitialLoad));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetUserInitialLoad) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCityDropDownListByStateId([FromBody] GetCityListRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _userDomain.GetCityDropDownListByStateId(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetCityDropDownListByStateId));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetCityDropDownListByStateId) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<int?>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveUser([FromBody] SaveUserRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _userDomain.SaveUser(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<int?>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<int?>(content));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(SaveUser));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(SaveUser) }] });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<UserListResponse>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUserList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _userDomain.GetUserList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<UserListResponse>>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<List<UserListResponse>>(content));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetUserList));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetUserList) }] });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Test([FromQuery] int userId, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _userDomain.Test(userId, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<object>(content));
                }
                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(Test));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(Test) }] });
            }
        }
    }
}
