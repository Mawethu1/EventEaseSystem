using System.IO;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public interface IPdfService
    {
        Task<Stream> GenerateBookingConfirmationPdfAsync(string eventName, DateTime eventDate, decimal amount);
        Task<Stream> GenerateEventSchedulePdfAsync(string eventName, DateTime eventDate, string venueName);
        Task<Stream> GenerateVenueBookingReportPdfAsync(string venueName, DateTime startDate, DateTime endDate);
    }
}