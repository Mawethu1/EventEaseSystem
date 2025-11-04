using EventEaseSystem.Configuration;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendBookingConfirmationAsync(string toEmail, string eventName, DateTime eventDate)
        {
            var message = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = $"Booking Confirmation - {eventName}",
                Body = $@"Dear Customer,
                        Thank you for booking {eventName} on {eventDate.ToString("dd/MM/yyyy")}.
                        We look forward to seeing you at the event.
                        Best regards,
                        EventEase Team",
                IsBodyHtml = true
            };

            message.To.Add(toEmail);

            using var smtp = new SmtpClient(_settings.SmtpServer)
            {
                Port = _settings.SmtpPort,
                Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword),
                EnableSsl = _settings.EnableSsl
            };

            await smtp.SendMailAsync(message);
        }

        
    }
}
