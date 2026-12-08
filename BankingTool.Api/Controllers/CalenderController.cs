using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library.Dto.RequestDto.Calender;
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
    public class CalenderController(ICalenderService calenderService,
        IValidatorService validatorService, ICacheProvider cacheProvider, IHttpContextAccessor httpContextAccessor) : HandleRequest(validatorService, cacheProvider, httpContextAccessor)
    {
        private readonly ICalenderService _calenderService = calenderService;

        [HttpGet]
        [ProducesResponseType(typeof(ResponseDto<List<CalendarEventDto>>), 200)]
        [ProducesResponseType(typeof(ResponseDto<List<CalendarEventDto>>), 400)]
        public Task<IActionResult> GetCalendarEventList()
        {
            return HandleRequestAsync<bool?, List<CalendarEventDto>>(
                null,
                null,
                () => _calenderService.GetCalendarEventList()
            );
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResponseDto<int?>), 200)]
        [ProducesResponseType(typeof(ResponseDto<int?>), 400)]
        public Task<IActionResult> AddEvent(AddEventRequestObject model)
        {
            return HandleRequestAsync<AddEventRequestObject, int?>(
                model,
                ValidationRules.AddEventRequestRules,
                () => _calenderService.AddEvent(model.Request.CalendarEvent)
            );
        }
    }
}
