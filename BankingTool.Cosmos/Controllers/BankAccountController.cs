using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.BankAccount;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BankAccountController(IBankAccountDomain bankAccountDomain, IRequestValidationService requestValidationService,
        ILogger<BankAccountController> logger) : ControllerBase
    {
        private readonly IBankAccountDomain _bankAccountDomain = bankAccountDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<BankAccountController> _logger = logger;

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCreateAccountInitialLoad(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _bankAccountDomain.GetCreateAccountInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetCreateAccountInitialLoad));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors
                    {
                        ErrorMessage = ex.Message,
                        PropertyName = nameof(GetCreateAccountInitialLoad)
                    }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(CreateAccount));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.CreateAccount(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(CreateAccount));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors
                    {
                        ErrorMessage = ex.Message,
                        PropertyName = nameof(CreateAccount)
                    }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBankDetailsWithoutCustomerAndAccountType([FromBody] GetBankDetailWithoutCustomerAndAccountTypeRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetBankDetailsWithoutCustomerAndAccountType));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.GetBankDetailsWithoutCustomerAndAccountType(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBankDetailsWithoutCustomerAndAccountType));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBankDetailsWithoutCustomerAndAccountType) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> IsCustomerHasCreditCardInThatBank([FromBody] IsCustomerHasCreditCardInThatBankRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(IsCustomerHasCreditCardInThatBank));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.IsCustomerHasCreditCardInThatBank(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(IsCustomerHasCreditCardInThatBank));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(IsCustomerHasCreditCardInThatBank) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<GetTransactionsListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TransactionsListForCustomer([FromBody] TransactionsListForCustomerRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(TransactionsListForCustomer));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.TransactionsListForCustomer(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<GetTransactionsListResponse>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetTransactionsListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(TransactionsListForCustomer));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(TransactionsListForCustomer) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<GetTransactionsListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TransactionList([FromBody] TransactionListRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(TransactionList));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.TransactionList(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<GetTransactionsListResponse>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetTransactionsListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(TransactionList));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(TransactionList) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BankDropDownList(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _bankAccountDomain.BankDropDownList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(BankDropDownList));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(BankDropDownList) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAccountTypeDropDownListByCustomerIdAndBankId([FromBody] GetAccountTypeDropDownListRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetAccountTypeDropDownListByCustomerIdAndBankId));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.GetAccountTypeDropDownListByCustomerIdAndBankId(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetAccountTypeDropDownListByCustomerIdAndBankId));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetAccountTypeDropDownListByCustomerIdAndBankId) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTransferAmountInitialLoad(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _bankAccountDomain.GetTransferAmountInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetTransferAmountInitialLoad));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetTransferAmountInitialLoad) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCustomerAccountsForCreditCard(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _bankAccountDomain.GetCustomerAccountsForCreditCard(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetCustomerAccountsForCreditCard));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetCustomerAccountsForCreditCard) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<decimal>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAccountBalance([FromBody] GetAccountBalanceRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetAccountBalance));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.GetAccountBalance(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<decimal>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<decimal>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetAccountBalance));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetAccountBalance) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TransferAmount([FromBody] TransferAmountRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(TransferAmount));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.TransferAmount(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(TransferAmount));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(TransferAmount) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetSelfTransferInitialLoad(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _bankAccountDomain.GetSelfTransferInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetSelfTransferInitialLoad));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetSelfTransferInitialLoad) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetToAccountListExcludedByAccountId([FromBody] GetToAccountListExcludedByAccountIdRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetToAccountListExcludedByAccountId));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.GetToAccountListExcludedByAccountId(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetToAccountListExcludedByAccountId));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetToAccountListExcludedByAccountId) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DepositAmount([FromBody] DepositAmountRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(DepositAmount));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.DepositAmount(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(DepositAmount));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(DepositAmount) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CashWithdraw([FromBody] CashWithdrawRequestObject? request, CancellationToken cancellationToken = default)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);

            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(CashWithdraw));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _bankAccountDomain.CashWithdraw(request!, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<bool>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(CashWithdraw));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(CashWithdraw) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetDashBoardInitialLoadResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetDashBoardInitialLoad(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _bankAccountDomain.GetDashBoardInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<GetDashBoardInitialLoadResponse>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetDashBoardInitialLoadResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetDashBoardInitialLoad));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetDashBoardInitialLoad) }]
                });
            }
        }
    }
}
