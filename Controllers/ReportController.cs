using Microsoft.AspNetCore.Mvc;
using EventManagement.Services;
using EventManagement.Models;

namespace EventManagement.Controllers
{
    [Route("api/Reports")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly EventReportService _service;

        public ReportController(EventReportService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var report = await _service.GetEventReportsAsync();
            return Ok(report);
        }

        
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcoming()
        {
            var report = await _service.GetUpcomingEventsAsync();
            return Ok(report);
        }
    }
}
