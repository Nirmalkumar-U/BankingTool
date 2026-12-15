using FinPilot.Library.Dto.InternalDto;

namespace FinPilot.Library.Dto.RequestDto.Calender
{
    public class AddEventRequestObject
    {
        public AddEventRequest Request { get; set; }
    }
    public class AddEventRequest
    {
        public CalendarEventDto CalendarEvent { get; set; }
    }
}
