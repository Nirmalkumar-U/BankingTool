using FinPilot.Api.Domain;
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
    public class WalletController(IWalletDomain walletDomain) : ControllerBase
    {
        private readonly IWalletDomain _walletDomain = walletDomain;

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetWalletListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetWalletList(CancellationToken cancellationToken)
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
    }
}
