using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public interface ICalendarService
    {
        Task<string> AddEventToCalendarAsync(string eventName, DateTime start, DateTime end);
        Task UpdateCalendarEventAsync(string eventId, string eventName, DateTime start, DateTime end);
        Task DeleteCalendarEventAsync(string eventId);
        Task<string> GetCalendarEventAsync(string eventId);
    }
}
