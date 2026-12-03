using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library;

namespace FinFlow.Service.IService
{
    public interface ICalenderService
    {
        Task<ResponseDto<List<CalendarEventDto>>> GetCalendarEventList();
        Task<ResponseDto<int?>> AddEvent(CalendarEventDto model);
    }
}
