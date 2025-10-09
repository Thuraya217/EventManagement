using AutoMapper;
using EventManagement.DTO;
using EventManagement.Repositories;
using System.Net.Http;

namespace EventManagement.Services
{
    public class EventReportService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public EventReportService(IEventRepository eventRepository, IMapper mapper)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;

        }

        // Generate event report
        public async Task<IEnumerable<EventReportDTO>> GetEventReportsAsync()
        {
            // Fetch all events with attendees
            var events = await _eventRepository.GetAllEventsAsync();

            return events.Select(ev => new EventReportDTO
            {
                EventId = ev.EventId,
                Title = ev.Title,
                MaxAttendees = ev.MaxAttendees,
                CurrentAttendees = ev.Attendees.Count,
                // Avoid division by zero
                FillPercentage = ev.MaxAttendees == 0 ? 0 : (ev.Attendees.Count * 100.0 / ev.MaxAttendees), 
                Attendees = ev.Attendees.Select(a => new AttendeeDTO
                {
                    AttendeeId = a.AttendeeId,
                    FullName = a.FullName,
                    Email = a.Email,
                    Phone = a.Phone,
                    RegisteredAt = a.RegisteredAt,
                    EventId = a.EventId
                }).ToList()
            }).ToList();
        }
        
    }
}
