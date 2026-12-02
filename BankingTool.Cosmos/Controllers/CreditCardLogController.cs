using BankingTool.Cosmos.Models;
using BankingTool.Cosmos.Service;
using Microsoft.AspNetCore.Mvc;

namespace BankingTool.Cosmos.Controllers
{
    [ApiController]
    [Route("api/credit-card-logs")]
    [ApiExplorerSettings(GroupName = "cosmos-v1")]
    [Produces("application/json")]
    public class CreditCardLogController(CreditCardLogService service) : ControllerBase
    {
        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType<CreditCardLog>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreditCardLog>> Create([FromBody] CreditCardLog log)
        {
            var created = await service.CreateAsync(log);
            return CreatedAtAction(nameof(GetByCard), new { cardNumber = created.CardNumber }, created);
        }

        [HttpGet("{cardNumber}")]
        [ProducesResponseType<List<CreditCardLog>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<CreditCardLog>>> GetByCard(string cardNumber)
        {
            var logs = await service.GetByCardAsync(cardNumber);
            return Ok(logs);
        }

        [HttpDelete("{logId}")]
        [ProducesResponseType<CreditCardLog>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreditCardLog>> Delete(string logId, [FromQuery] string cardNumber)
        {
            var log = await service.SoftDeleteAsync(logId, cardNumber);

            return log is null
                ? NotFound()
                : Ok(log);
        }
    }
}
