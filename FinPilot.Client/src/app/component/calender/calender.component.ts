import { ChangeDetectorRef, Component, ChangeDetectionStrategy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import {
  CalendarOptions,
  EventClickInfo,
  EventDisplayInfo,
  MountInfo
} from '@fullcalendar/angular';
import dayGridPlugin from '@fullcalendar/angular/daygrid';
import listPlugin from '@fullcalendar/angular/list';
import timeGridPlugin from '@fullcalendar/angular/timegrid';
import monarchThemePlugin from '@fullcalendar/angular/themes/monarch';
import { NotificationService } from '../../core/notificationService/notification-service';
import { CalenderService } from '../../core/service/calender.service';
import { ResponseDto } from '../../dto/internal-dto/response-dto';
import { CreateAddEventRequest } from '../../dto/request/calender/add-event-request';
import { CalendarEventDto } from '../../dto/request/calender/calendar-event-dto';
import { AddEventModalComponent } from './add-event-modal/add-event-modal.component';

export interface CalendarEvent {
  id: string;
  title: string;
  start: string;
  end?: string;
  allDay?: boolean;
  rrule?: string | object;
  duration?: string;
  extendedProps: {
    type: 'meeting' | 'reminder' | 'notes' | 'event' | 'holiday';
    description?: string;
  };
}

@Component({
    selector: 'app-calender',
    templateUrl: './calender.component.html',
    styleUrls: ['./calender.component.css'],
    changeDetection: ChangeDetectionStrategy.Eager,
    standalone: false
})
export class CalenderComponent {

  eventCount = 0;

  calendarOptions: CalendarOptions = {
    plugins: [monarchThemePlugin, dayGridPlugin, timeGridPlugin, listPlugin],
    initialView: 'timeGridWeek',
    height: 620,
    dayMaxEvents: 3,
    nowIndicator: true,
    weekends: true,
    headerToolbar: {
      left: 'prev,next today',
      center: 'title',
      right: 'dayGridMonth,timeGridWeek,timeGridDay'
    },
    events: [],
    eventTimeFormat: {
      hour: 'numeric',
      minute: '2-digit',
      meridiem: 'short' // Displays 'am' or 'pm' instead of 'a' or 'p'
    },
    eventClick: this.handleEventClick.bind(this),
    eventDidMount: this.handleEventDidMount.bind(this) // Add eventDidMount to set colors dynamically
  };

  constructor(private calendarService: CalenderService, private cdr: ChangeDetectorRef,
    private dialog: MatDialog, private notificationService: NotificationService) { }

  ngOnInit(): void {
    this.loadEvents();
  }

  loadEvents(): void {
    this.calendarService.getCalendarEventList().subscribe((response: ResponseDto<CalendarEventDto[]>) => {
      if (response.status && response.response) {
        let mappedEvents: CalendarEvent[] = response.response.map((dto: CalendarEventDto) => ({
          id: dto.calendarEventId.toString(),
          title: dto.title,
          start: dto.startDateTime,
          end: dto.endDateTime || undefined,
          allDay: dto.isAllDay,
          rrule: dto.recurrence || undefined,
          duration: dto.duration || undefined,
          extendedProps: {
            type: dto.eventType as 'meeting' | 'reminder' | 'notes' | 'event' | 'holiday',
            description: dto.description || undefined
          }
        }));
        this.eventCount = mappedEvents.length;
        this.calendarOptions.events = mappedEvents;
      } else {
        this.eventCount = 0;
        let messageList: string[] = [];
        if (Array.isArray(response?.errors) && response?.errors)
          messageList = [...response?.errors?.map(x => x.errorMessage), ...response?.validationErrors?.map(x => x.errorMessage)]
        messageList.push("Get Account Balance failed.");
        messageList.forEach((msg) => {
          this.notificationService.show(msg, 'error');
        });
      }
      this.cdr.detectChanges();
    });
  }

  handleEventClick(arg: EventClickInfo): void {
    const event = arg.event;
    const eventDetails = `Title: ${event.title}\nType: ${event.extendedProps['type']}\nStart: ${event.start}\nEnd: ${event.end || 'N/A'}`;
    alert(eventDetails); // Replace with a modal or custom UI
  }

  handleEventDidMount(arg: MountInfo<EventDisplayInfo>): void {
    const eventType = arg.event.extendedProps['type'];
    let backgroundColor: string;

    switch (eventType) {
      case 'meeting':
        backgroundColor = '#3788d8'; // Blue
        break;
      case 'reminder':
        backgroundColor = '#ff9f89'; // Orange
        break;
      case 'notes':
        backgroundColor = '#28a745'; // Green
        break;
      case 'event':
        backgroundColor = '#6f42c1'; // Purple
        break;
      default:
        backgroundColor = '#3788d8';
    }

    arg.el.style.backgroundColor = backgroundColor;
    arg.el.style.borderColor = backgroundColor;
  }

  addEvent(): void {
    const dialogRef = this.dialog.open(AddEventModalComponent, {
      width: '560px',
      maxWidth: '95vw',
      panelClass: 'calendar-event-dialog'
    });

    dialogRef.afterClosed().subscribe((result: CalendarEventDto) => {
      if (result) {
        let model = CreateAddEventRequest(result);
        this.calendarService.addEvent(model).subscribe((response: ResponseDto<number | null>) => {
          if (response.status == true) {
            this.notificationService.show("Event Added successfully", 'success');
            this.loadEvents()
          } else {
            let messageList: string[] = [];
            if (Array.isArray(response?.errors) && response?.errors)
              messageList = [...response?.errors?.map(x => x.errorMessage), ...response?.validationErrors?.map(x => x.errorMessage)]
            messageList.push("Get Account Balance failed.");
            messageList.forEach((msg) => {
              this.notificationService.show(msg, 'error');
            });
          }
        });
      }
    });
  }

}
