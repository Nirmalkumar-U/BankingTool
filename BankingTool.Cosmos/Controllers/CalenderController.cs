using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library.Dto.RequestDto.Calender;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CalenderController(
        ICalenderDomain calenderDomain,
        IRequestValidationService requestValidationService,
        ILogger<CalenderController> logger) : ControllerBase
    {
        private readonly ICalenderDomain _calenderDomain = calenderDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<CalenderController> _logger = logger;

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<CalendarEventDto>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCalendarEventList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _calenderDomain.GetCalendarEventList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<CalendarEventDto>>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<List<CalendarEventDto>>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetCalendarEventList));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetCalendarEventList) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<int?>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddEvent([FromBody] AddEventRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(AddEvent));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _calenderDomain.AddEvent(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<int?>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<int?>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(AddEvent));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(AddEvent) }]
                });
            }
        }
    }
}
