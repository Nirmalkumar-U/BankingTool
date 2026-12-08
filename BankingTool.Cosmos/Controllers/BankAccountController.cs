using FinPilot.Api.Domain;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.BankAccount;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BankAccountController(IBankAccountDomain bankAccountDomain) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType<GetTransactionsListResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TransactionsList(
            [FromBody] TransactionListRequestObject request,
            CancellationToken cancellationToken)
        {
            var response = await bankAccountDomain.TransactionList(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var successResponse = JsonHelper.DeserializeObject<ResponseDto<GetTransactionsListResponse>>(content);
                return Ok(successResponse);
            }

            var errorResponse = JsonHelper.DeserializeErrorResponse<GetTransactionsListResponse>(content);
            return StatusCode((int)response.StatusCode, errorResponse);
        }
    }
}
