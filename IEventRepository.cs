using EventEaseSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventEaseSystem.Data
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task<Event> GetByIdAsync(int id);
        Task AddAsync(Event @event);
        Task UpdateAsync(Event @event);
        Task DeleteAsync(int id);
        Task<IEnumerable<Event>> SearchAsync(string searchTerm);
    }
}


