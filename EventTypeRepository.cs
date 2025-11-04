using EventEaseSystem.Data;
using EventEaseSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EventEaseSystem.Data.Repositories
{
    public class EventTypeRepository : IEventTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public EventTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EventType>> GetAllAsync()
        {
            return await _context.EventTypes.ToListAsync();
        }

        public async Task<EventType> GetByIdAsync(int id)
        {
            return await _context.EventTypes.FindAsync(id);
        }

        public async Task AddAsync(EventType eventType)
        {
            await _context.EventTypes.AddAsync(eventType);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EventType eventType)
        {
            _context.EventTypes.Update(eventType);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var eventType = await _context.EventTypes.FindAsync(id);
            if (eventType != null)
            {
                _context.EventTypes.Remove(eventType);
                await _context.SaveChangesAsync();
            }
        }
    }
}
