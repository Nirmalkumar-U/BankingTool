using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FinFlow.Service.IService;
using FinFlow.Api.ValidationRuleBuilder;
using LazyCache;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinPilot.Library.Dto.BaseDto;

namespace FinFlow.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]/[action]")]
    public class BulkTransactionController(IBulkTransactionService bulkTransaction,
        IValidatorService validatorService, ICacheProvider cacheProvider, IHttpContextAccessor httpContextAccessor) : HandleRequest(validatorService, cacheProvider, httpContextAccessor)
    {
        private readonly IBulkTransactionService _bulkTransactionService = bulkTransaction;

        [HttpPost]
        [ProducesResponseType(typeof(ResponseDto<bool>), 200)]
        [ProducesResponseType(typeof(ResponseDto<bool>), 400)]
        public Task<IActionResult> BulkTransaction(BulkTransactionRequestObject model)
        {
            return HandleRequestAsync<BulkTransactionRequestObject, bool>(
                model,
                ValidationRules.BulkTransactionRequestRules,
                () => _bulkTransactionService.BulkTransaction(model)
            );
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseDto<bool>), 200)]
        [ProducesResponseType(typeof(ResponseDto<bool>), 400)]
        public Task<IActionResult> GetBulkTransactionInitialLoad()
        {
            return HandleRequestAsync<BulkTransactionRequestObject, bool>(
                null,
                null,
                () => _bulkTransactionService.GetBulkTransactionInitialLoad()
            );
        }
    }
}
