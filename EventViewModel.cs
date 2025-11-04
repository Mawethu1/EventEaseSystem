using System;
using System.Collections.Generic;

namespace EventEaseSystem.Models.ViewModels
{
    public class EventViewModel
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public decimal? Price { get; set; }
        public int VenueId { get; set; }
        public string VenueName { get; set; }
        public int EventTypeId { get; set; }
        public string EventTypeName { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsFeatured { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentBookings { get; set; }
        public string ImageUrl { get; set; }
        public int AvailableSeats { get; set; }
        public IEnumerable<BookingViewModel> Bookings { get; set; }
    }

}