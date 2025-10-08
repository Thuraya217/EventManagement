using EventManagement.Models;

namespace EventManagement.Repositories
{
    public interface IAttendeeRepository
    {
        Task AddAttendeeAsync(Attendee attendee);
        Task DeleteAttendeeAsync(int id);
        Task<IEnumerable<Attendee>> GetAllAttendesAsync();
        Task<List<Attendee>> GetAttendeesByEventAsync(int eventId);
        Task UpdateAttendeeAsync(Attendee attendee);
    }
}