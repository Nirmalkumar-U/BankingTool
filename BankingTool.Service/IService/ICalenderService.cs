using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library.Dto.BaseDto;

namespace FinFlow.Service.IService
{
    public interface ICalenderService
    {
        Task<ResponseDto<List<CalendarEventDto>>> GetCalendarEventList();
        Task<ResponseDto<int?>> AddEvent(CalendarEventDto model);
    }
}
