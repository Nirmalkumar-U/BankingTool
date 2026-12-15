using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Dto.RequestDto.Wallet;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class WalletController(IWalletDomain walletDomain, IRequestValidationService requestValidationService,
        ILogger<WalletController> logger) : ControllerBase
    {
        private readonly IWalletDomain _walletDomain = walletDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<WalletController> _logger = logger;

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateWallet([FromBody] CreateWalletRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid) return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });

            try
            {
                var response = await _walletDomain.CreateWallet(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(CreateWallet)); }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetWalletListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _walletDomain.GetWalletList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode) return Ok(JsonHelper.DeserializeObject<ResponseDto<GetWalletListResponse>>(content));
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<GetWalletListResponse>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(GetWalletList)); }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<GetWalletTransactionListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletTransactionList([FromBody] GetWalletTransactionListRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            { 
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors }); 
            }

            try
            {
                var response = await _walletDomain.GetWalletTransactionList(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<GetWalletTransactionListResponse>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<GetWalletTransactionListResponse>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(GetWalletTransactionList)); }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangeWalletStatus([FromBody] ChangeWalletStatusRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _walletDomain.ChangeWalletStatus(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(ChangeWalletStatus)); }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DepositWalletAmount([FromBody] DepositWalletAmountRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _walletDomain.DepositWalletAmount(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(DepositWalletAmount)); }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletDepositInitialLoad(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _walletDomain.GetWalletDepositInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(GetWalletDepositInitialLoad)); }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletTransferInitialLoad(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _walletDomain.GetWalletTransferInitialLoad(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(GetWalletTransferInitialLoad)); }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> WalletTransfer([FromBody] WalletTransferRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _walletDomain.WalletTransfer(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<bool>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(WalletTransfer)); }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<decimal>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletBalance([FromBody] GetWalletBalanceRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _walletDomain.GetWalletBalance(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<decimal>>(content));
                }
                return StatusCode((int)response.StatusCode, JsonHelper.DeserializeErrorResponse<decimal>(content));
            }
            catch (Exception ex) { return WalletBadRequest(ex, nameof(GetWalletBalance)); }
        }

        private BadRequestObjectResult WalletBadRequest(Exception ex, string actionName)
        {
            _logger.LogError(ex, "Error occurred while processing {ActionName}.", actionName);
            return BadRequest(new ErrorResponse
            {
                Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = actionName }]
            });
        }
    }
}
