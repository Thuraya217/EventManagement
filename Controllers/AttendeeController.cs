using Microsoft.AspNetCore.Mvc;
using EventManagement.Repositories;
using EventManagement.Models;
using EventManagement.Services;
using EventManagement.DTO;

namespace EventManagement.Controllers
{
    [Route("api/Attendee")]
    [ApiController]
    public class AttendeeController : ControllerBase
    {
        private readonly AttendeeService _attendeeService;

        public AttendeeController(AttendeeService attendeeService)
        {
            _attendeeService = attendeeService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int eventId)
        {
            var attendees = await _attendeeService.GetAttendeesByEventAsync(eventId);
            return Ok(attendees);
        }

        // register an attendee to an event 
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AttendeeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var attendee = await _attendeeService.RegisterAttendeeAsync(dto);
            return CreatedAtAction(nameof(Get), new { eventId = attendee.EventId }, attendee);
        }
    }
}
