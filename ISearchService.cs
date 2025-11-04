using EventEaseSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public interface ISearchService
    {
        Task<IEnumerable<Event>> SearchEventsAsync(string searchTerm, int page, int pageSize);
        Task<IEnumerable<Venue>> SearchVenuesAsync(string searchTerm, int page, int pageSize);
        Task<IEnumerable<Booking>> SearchBookingsAsync(string searchTerm, int page, int pageSize);
    }
}