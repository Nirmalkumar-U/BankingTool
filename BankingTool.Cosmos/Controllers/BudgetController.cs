using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BudgetController(
        IBudgetDomain budgetDomain,
        IRequestValidationService requestValidationService,
        ILogger<BudgetController> logger) : ControllerBase
    {
        private readonly IBudgetDomain _budgetDomain = budgetDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<BudgetController> _logger = logger;

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBudgetAccount([FromBody] CreateBudgetAccountRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(CreateBudgetAccount));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.CreateBudgetAccount(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(CreateBudgetAccount));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(CreateBudgetAccount) }] });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetBudgetListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBudgetList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _budgetDomain.GetBudgetList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<GetBudgetListResponse>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetBudgetListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBudgetList));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBudgetList) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<GetBudgetTransactionListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBudgetTransactionList([FromBody] GetBudgetTransactionListRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetBudgetTransactionList));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.GetBudgetTransactionList(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<GetBudgetTransactionListResponse>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetBudgetTransactionListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBudgetTransactionList));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBudgetTransactionList) }] });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetBudgetNotificationListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBudgetNotificationList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _budgetDomain.GetBudgetNotificationList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<GetBudgetNotificationListResponse>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetBudgetNotificationListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBudgetNotificationList));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBudgetNotificationList) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AcceptBudgetTransaction([FromBody] AcceptBudgetTransactionRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(AcceptBudgetTransaction));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.AcceptBudgetTransaction(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(AcceptBudgetTransaction));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(AcceptBudgetTransaction) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RejectBudgetTransaction([FromBody] RejectBudgetTransactionRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(RejectBudgetTransaction));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.RejectBudgetTransaction(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(RejectBudgetTransaction));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(RejectBudgetTransaction) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangeBudgetAccountStatus([FromBody] ChangeBudgetAccountStatusRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(ChangeBudgetAccountStatus));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.ChangeBudgetAccountStatus(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(ChangeBudgetAccountStatus));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(ChangeBudgetAccountStatus) }] });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBudgetDropdownList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _budgetDomain.GetBudgetDropdownList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBudgetDropdownList));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBudgetDropdownList) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<decimal>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetToBudgetDropdownListAndBalanceOfBudgetAccount([FromBody] GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetToBudgetDropdownListAndBalanceOfBudgetAccount));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.GetToBudgetDropdownListAndBalanceOfBudgetAccount(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<decimal>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<decimal>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetToBudgetDropdownListAndBalanceOfBudgetAccount));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetToBudgetDropdownListAndBalanceOfBudgetAccount) }] });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveBudgetTransaction([FromBody] SaveBudgetTransactionRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(SaveBudgetTransaction));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetDomain.SaveBudgetTransaction(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(SaveBudgetTransaction));
                return BadRequest(new ErrorResponse { Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(SaveBudgetTransaction) }] });
            }
        }
    }
}
