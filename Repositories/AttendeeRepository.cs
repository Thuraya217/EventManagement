
using System.Collections.Generic;
using System.Linq;
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EventManagement.Repositories
{
    public class AttendeeRepository : IAttendeeRepository
    {
        private readonly EventDBContext _context;

        public AttendeeRepository(EventDBContext context)
        {
            _context = context;
        }

        public async Task AddAttendeeAsync(Attendee attendee)
        {
            await _context.Attendees.AddAsync(attendee);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Attendee>> GetAttendeesByEventAsync(int eventId)
        {
            return await _context.Attendees
                .Where(a => a.EventId == eventId)
                .ToListAsync();
        }

        public async Task UpdateAttendeeAsync(Attendee attendee)
        {
            _context.Attendees.Update(attendee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAttendeeAsync(int id)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee != null)
            {
                _context.Attendees.Remove(attendee);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<Attendee>> GetAllAttendesAsync()
        {
            return await _context.Attendees.ToListAsync();
        }
    }
}
