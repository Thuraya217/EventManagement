using AutoMapper;
using EventManagement.DTO;
using EventManagement.Models;
using EventManagement.Repositories;

namespace EventManagement.Services
{
    public class AttendeeService
    {
        private readonly IAttendeeRepository _attendeeRepository;
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public AttendeeService(IAttendeeRepository attendeeRepository, IEventRepository eventRepository, IMapper mapper)
        {
            _attendeeRepository = attendeeRepository;
            _eventRepository = eventRepository;
            _mapper = mapper;
        }

        // Get attendees by EventId
        public async Task<IEnumerable<AttendeeDTO>> GetAttendeesByEventAsync(int eventId)
        {
            var attendees = await _attendeeRepository.GetAttendeesByEventAsync(eventId);
            return _mapper.Map<IEnumerable<AttendeeDTO>>(attendees);
        }


        // Register attendee with business rules
        public async Task<AttendeeDTO> RegisterAttendeeAsync(AttendeeDTO dto)
        {
            // Validate event existence
            var ev = await _eventRepository.GetEventByIdAsync(dto.EventId); 
            if (ev == null)
                throw new Exception("Event not found.");

            // Check if event is full
            if (ev.Attendees.Count >= ev.MaxAttendees)
                throw new Exception("Event is full.");

            // Prevent duplicate email registrations for the same event
            if (ev.Attendees.Any(a => a.Email == dto.Email))
                throw new Exception("Email already registered for this event.");

            // Map DTO to entity
            var attendee = _mapper.Map<Attendee>(dto);

            await _attendeeRepository.AddAttendeeAsync(attendee);
            return _mapper.Map<AttendeeDTO>(attendee);
        }
    }
}
