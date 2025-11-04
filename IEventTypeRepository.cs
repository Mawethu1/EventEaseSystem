using System.Threading.Tasks;
using EventEaseSystem.Models;

namespace EventEaseSystem.Data.Repositories
{
    public interface IEventTypeRepository
    {
        Task<IEnumerable<EventType>> GetAllAsync();
        Task<EventType> GetByIdAsync(int id);
        Task AddAsync(EventType eventType);
        Task UpdateAsync(EventType eventType);
        Task DeleteAsync(int id);
    }
}
