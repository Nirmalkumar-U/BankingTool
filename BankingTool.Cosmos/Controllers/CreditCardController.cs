using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.CreditCard;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto.CreditCard;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CreditCardController(
        ICreditCardDomain creditCardDomain,
        ICreditCardTransactionDomain transactionDomain,
        ICreditCardStatementDomain statementDomain,
        IRequestValidationService requestValidationService,
        ILogger<CreditCardController> logger) : ControllerBase
    {
        private readonly ICreditCardDomain _creditCardDomain = creditCardDomain;
        private readonly ICreditCardTransactionDomain _transactionDomain = transactionDomain;
        private readonly ICreditCardStatementDomain _statementDomain = statementDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<CreditCardController> _logger = logger;

        [HttpGet]
        public async Task<IActionResult> GetCreditCardDashboardInitialLoad(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _creditCardDomain.GetCreditCardDashboardInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<CreditCardDashboardInitialLoadResponse>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<CreditCardDashboardInitialLoadResponse>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(GetCreditCardDashboardInitialLoad)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerCreditCards(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _creditCardDomain.GetCustomerCreditCards(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<CreditCardResponseListObject>>(content)); 
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<CreditCardResponseListObject>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(GetCustomerCreditCards)); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApplyCreditCard([FromBody] CreditCardApplicationRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid) return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            try
            {
                var response = await _creditCardDomain.ApplyCreditCard(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content)); 
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(ApplyCreditCard)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCardDetails([FromQuery] int creditCardId, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _creditCardDomain.GetCardDetails(creditCardId, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<CreditCardResponseObject>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<CreditCardResponseObject>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(GetCardDetails)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCardLimit([FromQuery] int creditCardId, [FromQuery] decimal newLimit, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _creditCardDomain.UpdateCardLimit(creditCardId, newLimit, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(UpdateCardLimit)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> CloseCreditCard([FromQuery] int creditCardId, [FromQuery] string closureReason = "", CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _creditCardDomain.CloseCreditCard(creditCardId, closureReason, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(CloseCreditCard)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> BlockCreditCard([FromQuery] int creditCardId, [FromQuery] string blockReason = "", CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _creditCardDomain.BlockCreditCard(creditCardId, blockReason, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(BlockCreditCard)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> UnblockCreditCard([FromQuery] int creditCardId, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _creditCardDomain.UnblockCreditCard(creditCardId, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(UnblockCreditCard)); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> RecordTransaction([FromBody] RecordCreditCardTransactionRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid) return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            try
            {
                var response = await _transactionDomain.RecordTransaction(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(RecordTransaction)); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment([FromBody] ProcessCreditCardPaymentRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid) return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            try
            {
                var response = await _transactionDomain.ProcessPayment(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(ProcessPayment)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactionHistory([FromQuery] int creditCardId, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _transactionDomain.GetTransactionHistory(creditCardId, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<TransactionResponseListObject>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<TransactionResponseListObject>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(GetTransactionHistory)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetStatementHistory([FromQuery] int creditCardId, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _statementDomain.GetStatementHistory(creditCardId, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<StatementResponseListObject>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<StatementResponseListObject>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(GetStatementHistory)); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetStatementWithDetails([FromQuery] int statementId, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _statementDomain.GetStatementWithDetails(statementId, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) 
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<StatementResponseObject>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<StatementResponseObject>(content));
            }
            catch (Exception ex) 
            { 
                return BadRequestException(ex, nameof(GetStatementWithDetails)); 
            }
        }

        private BadRequestObjectResult BadRequestException(Exception ex, string actionName)
        {
            _logger.LogError(ex, "Error occurred while processing {ActionName}.", actionName);
            return BadRequest(new ErrorResponse
            {
                Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = actionName }]
            });
        }
    }
}

