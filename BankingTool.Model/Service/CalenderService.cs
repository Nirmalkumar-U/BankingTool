using FinPilot.Library.Dto.RequestDto.Calender;

namespace FinPilot.Library.Service
{
    public interface ICalenderService
    {
        Task<HttpResponseMessage> GetCalendarEventList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> AddEvent(AddEventRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class CalenderService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), ICalenderService
    {
        public async Task<HttpResponseMessage> GetCalendarEventList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetCalendarEventListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> AddEvent(AddEventRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.AddEventPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
