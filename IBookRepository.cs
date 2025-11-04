using EventEaseSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventEaseSystem.Data
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<Booking> GetByIdAsync(int id);
        Task AddAsync(Booking booking);
        Task UpdateAsync(Booking booking);
        Task DeleteAsync(int id);
        Task<IEnumerable<Booking>> SearchAsync(string searchTerm);
    }
}

