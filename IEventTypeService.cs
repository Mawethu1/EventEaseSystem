using System.Threading.Tasks;
using EventEaseSystem.Models;

namespace EventEaseSystem.Services.Interfaces
{
    public interface IEventTypeService
    {
        Task<IEnumerable<EventType>> GetAllAsync();
        Task<EventType> GetByIdAsync(int id);
        Task AddAsync(EventType eventType);
        Task UpdateAsync(EventType eventType);
        Task DeleteAsync(int id);
    }
}
