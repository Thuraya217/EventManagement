using AutoMapper;
using EventManagement.DTO;
using EventManagement.Models;
using EventManagement.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventManagement.Services
{
    public class EventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public EventService(IEventRepository eventRepository, IMapper mapper)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
        }

        // Get all events with filtering and sorting
        public async Task<IEnumerable<EventDTO>> GetAllEventsAsync()
        {
            var events = await _eventRepository.GetAllEventsAsync();
            return _mapper.Map<IEnumerable<EventDTO>>(events);
        }

        // Get single event by id
        public async Task<EventDTO?> GetEventByIdAsync(int id)
        {
            var ev = await _eventRepository.GetEventByIdAsync(id);
            return ev == null ? null : _mapper.Map<EventDTO>(ev);
        }

        // Create event with business rules
        public async Task<EventDTO> CreateEventAsync(EventCreateDTO dto)
        {
            if (dto.MaxAttendees < 10 || dto.MaxAttendees > 500)
                throw new Exception("MaxAttendees must be between 10 and 500.");

            if (dto.Date < DateTime.Now)
                throw new Exception("Event date cannot be in the past.");

            // Map DTO to entity
            var ev = _mapper.Map<Event>(dto);

            await _eventRepository.AddEventAsync(ev);
            return _mapper.Map<EventDTO>(ev);
        }

        // Get all events with optional filtering and sorting
        public async Task<IEnumerable<EventDTO>> GetEventsAsync(
            string? location = null,
            DateTime? date = null,
            string? sortBy = null,     
            bool ascending = true) 
        {
            var events = await _eventRepository.GetAllEventsAsync();

            // Filtering
            if (!string.IsNullOrEmpty(location))
                events = events.Where(e => e.Location.Contains(location, StringComparison.OrdinalIgnoreCase));

            if (date.HasValue)
                events = events.Where(e => e.Date.Date == date.Value.Date);

            // Sorting
            events = sortBy?.ToLower() switch
            {
                "date" => ascending ? events.OrderBy(e => e.Date) : events.OrderByDescending(e => e.Date),
                "attendeecount" => ascending ? events.OrderBy(e => e.Attendees.Count) : events.OrderByDescending(e => e.Attendees.Count),
                _ => events
            };

            return _mapper.Map<IEnumerable<EventDTO>>(events);
        }
    }
}
