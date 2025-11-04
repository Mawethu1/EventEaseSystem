using System.Collections.Generic;
using EventEaseSystem.Models;

namespace EventEaseSystem.Models.ViewModels
{
    public class EventDetailsViewModel
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public decimal Price { get; set; }
        public Venue Venue { get; set; }
        public EventType EventType { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsFeatured { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentBookings { get; set; }
        public IEnumerable<Booking> Bookings { get; set; }
    }
}