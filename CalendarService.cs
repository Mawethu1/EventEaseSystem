using Microsoft.AspNetCore.Mvc;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using EventEaseSystem.Configuration;
using EventEaseSystem.Models;
using Microsoft.Extensions.Options;

namespace EventEaseSystem.Services
{
    public interface ICalendarService
    {
        Task AddEventToCalendarAsync(string title, DateTime start, DateTime end, string description, string location);
        Task UpdateCalendarEventAsync(string eventId, string title, DateTime start, DateTime end, string description, string location);
        Task DeleteCalendarEventAsync(string eventId);
        Task<Event> GetCalendarEventAsync(string eventId);
    }

    public class CalendarService : ICalendarService
    {
        private readonly ILogger<CalendarService> _logger;
        private readonly CalendarSettings _calendarSettings;
        private readonly CalendarService _calendarClient;

        public CalendarService(ILogger<CalendarService> logger, IOptions<CalendarSettings> calendarSettings)
        {
            _logger = logger;
            _calendarSettings = calendarSettings.Value;

            var credential = GoogleCredential.FromFile(_calendarSettings.CredentialsPath);
            _calendarClient = new CalendarService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = _calendarSettings.ApplicationName
            });
        }

        public async Task AddEventToCalendarAsync(string title, DateTime start, DateTime end, string description, string location)
        {
            try
            {
                var @event = new Event
                {
                    Summary = title,
                    Location = location,
                    Description = description,
                    Start = new EventDateTime()
                    {
                        DateTime = start,
                        TimeZone = "UTC"
                    },
                    End = new EventDateTime()
                    {
                        DateTime = end,
                        TimeZone = "UTC"
                    }
                };

                var request = _calendarClient.Events.Insert(@event, _calendarSettings.CalendarId);
                return await request.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add event to calendar");
                throw new InvalidOperationException("Failed to add event to calendar", ex);
            }
        }

        public async Task UpdateCalendarEventAsync(string eventId, string title, DateTime start, DateTime end, string description, string location)
        {
            try
            {
                var @event = new Event
                {
                    Summary = title,
                    Location = location,
                    Description = description,
                    Start = new EventDateTime()
                    {
                        DateTime = start,
                        TimeZone = "UTC"
                    },
                    End = new EventDateTime()
                    {
                        DateTime = end,
                        TimeZone = "UTC"
                    }
                };

                var request = _calendarClient.Events.Update(@event, _calendarSettings.CalendarId, eventId);
                return await request.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update calendar event");
                throw new InvalidOperationException("Failed to update calendar event", ex);
            }
        }

        public async Task DeleteCalendarEventAsync(string eventId)
        {
            try
            {
                var request = _calendarClient.Events.Delete(_calendarSettings.CalendarId, eventId);
                await request.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete calendar event");
                throw new InvalidOperationException("Failed to delete calendar event", ex);
            }
        }

        public async Task<Event> GetCalendarEventAsync(string eventId)
        {
            try
            {
                var request = _calendarClient.Events.Get(_calendarSettings.CalendarId, eventId);
                return await request.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get calendar event");
                throw new InvalidOperationException("Failed to get calendar event", ex);
            }
        }
    }
}
