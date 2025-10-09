using Microsoft.AspNetCore.Mvc;
using EventManagement.Repositories;
using EventManagement.Models;
using EventManagement.Services;
using EventManagement.DTO;

namespace EventManagement.Controllers
{
    [Route("api/Events")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly EventService _eventService;

        public EventController(EventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ev = await _eventService.GetEventByIdAsync(id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EventCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdEvent = await _eventService.CreateEventAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdEvent.EventId }, createdEvent);
        }

        // Get events with filtering and sorting
        [HttpGet("filter")]
        public async Task<IActionResult> GetEvents(
            string? location,
            DateTime? date,
            string? sortBy,
            bool ascending = true)
        {
            var events = await _eventService.GetEventsAsync(location, date, sortBy, ascending);
            return Ok(events);
        }

    }
}
