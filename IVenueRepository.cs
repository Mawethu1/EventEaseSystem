using EventEaseSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventEaseSystem.Data
{
    public interface IVenueRepository
    {
        Task<IEnumerable<Venue>> GetAllAsync();
        Task<Venue> GetByIdAsync(int id);
        Task AddAsync(Venue venue);
        Task UpdateAsync(Venue venue);
        Task DeleteAsync(int id);
        Task<IEnumerable<Venue>> SearchAsync(string searchTerm);
    }
}
