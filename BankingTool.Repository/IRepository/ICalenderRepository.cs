using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library.Model;

namespace FinFlow.Repository.IRepository
{
    public interface ICalenderRepository
    {
        Task<List<CalendarEventDto>> GetCalendarEventList();
        Task<int?> InsertEvent(CalendarEvent model);
    }
}
