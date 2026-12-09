using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "cosmos-v1")]
    [Produces("application/json")]
    public class WalletController(IWalletDomain walletDomain, IRequestValidationService requestValidationService,
        ILogger<WalletController> logger) : ControllerBase
    {
        private readonly IWalletDomain _walletDomain = walletDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<WalletController> _logger = logger;

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetWalletListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _walletDomain.GetWalletList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var successResponse = JsonHelper.DeserializeObject<ResponseDto<GetWalletListResponse>>(content);
                    return Ok(successResponse);
                }

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetWalletListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving the transaction list.");
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors
                    {
                        ErrorMessage = ex.Message,
                        PropertyName = nameof(GetWalletList)
                    }]
                });
            }
        }
    }
}
