using EventManagement.Models;

namespace EventManagement.Repositories
{
    public interface IEventRepository
    {
        Task AddEventAsync(Event ev);
        Task DeleteEventAsync(int id);
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(int id);
        Task UpdateEventAsync(Event ev);
    }
}