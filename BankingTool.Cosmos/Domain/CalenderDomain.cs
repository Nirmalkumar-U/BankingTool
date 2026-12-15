using FinPilot.Library.Dto.RequestDto.Calender;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface ICalenderDomain
    {
        Task<HttpResponseMessage> GetCalendarEventList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> AddEvent(AddEventRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class CalenderDomain(ICalenderService calenderService) : ICalenderDomain
    {
        private readonly ICalenderService _calenderService = calenderService;

        public async Task<HttpResponseMessage> GetCalendarEventList(CancellationToken cancellationToken = default)
        {
            return await _calenderService.GetCalendarEventList(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> AddEvent(AddEventRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _calenderService.AddEvent(requestObject, cancellationToken).ConfigureAwait(false);
        }
    }
}
