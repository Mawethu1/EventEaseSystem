using EventEaseSystem.Models;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(string toEmail, string eventName, DateTime eventDate);
        Task SendEventReminderAsync(string toEmail, string eventName, DateTime eventDate);
        Task SendPaymentConfirmationAsync(string toEmail, string eventName, decimal amount);
        Task SendAdminNotificationAsync(string subject, string message);
    }
}



