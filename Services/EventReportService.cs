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
        public async Task<IEnumerable<UpcomingEventReportDTO>> GetUpcomingEventsAsync()
        {
            // Get current date and date 30 days from now
            var now = DateTime.Now;
            var in30Days = now.AddDays(30);

            // Fetch all events
            var events = await _eventRepository.GetAllEventsAsync();

            // Filter and project to DTO
            var upcoming = events
                .Where(e => e.Date >= now && e.Date <= in30Days)
                .Select(ev => new UpcomingEventReportDTO
                {
                    Title = ev.Title,
                    Date = ev.Date,
                    Location = ev.Location,
                    AttendeeCount = ev.Attendees.Count
                })
                .ToList();

            return upcoming;
        }
    }
}
