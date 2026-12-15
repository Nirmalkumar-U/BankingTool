using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.MutualFunds;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class MutualFundsController(
        IMutualFundsDomain mutualFundsDomain,
        IRequestValidationService requestValidationService,
        ILogger<MutualFundsController> logger) : ControllerBase
    {
        private readonly IMutualFundsDomain _mutualFundsDomain = mutualFundsDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<MutualFundsController> _logger = logger;

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<MutualFundsDto>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMutualFunds(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mutualFundsDomain.GetAllMutualFunds(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<MutualFundsDto>>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<List<MutualFundsDto>>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetAllMutualFunds));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetAllMutualFunds) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<UserInvestmentProfileDto>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUserInvestmentProfile(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mutualFundsDomain.GetUserInvestmentProfile(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<UserInvestmentProfileDto>>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<List<UserInvestmentProfileDto>>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetUserInvestmentProfile));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetUserInvestmentProfile) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<MutualFundsDto>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMutualFundsInDB(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mutualFundsDomain.GetAllMutualFundsInDB(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<MutualFundsDto>>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<List<MutualFundsDto>>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetAllMutualFundsInDB));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetAllMutualFundsInDB) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<UserInvestmentDto>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllUserInvestment(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mutualFundsDomain.GetAllUserInvestment(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<UserInvestmentDto>>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<List<UserInvestmentDto>>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetAllUserInvestment));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetAllUserInvestment) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveSchemes([FromBody] List<string> codes, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(codes, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(SaveSchemes));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _mutualFundsDomain.SaveSchemes(codes, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(SaveSchemes));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(SaveSchemes) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> InsertUserInvestment([FromBody] InsertUserInvestmentRequest request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(InsertUserInvestment));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _mutualFundsDomain.InsertUserInvestment(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(InsertUserInvestment));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(InsertUserInvestment) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> InsertDailyMutualFundValue(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mutualFundsDomain.InsertDailyMutualFundValue(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(InsertDailyMutualFundValue));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(InsertDailyMutualFundValue) }]
                });
            }
        }
    }
}
