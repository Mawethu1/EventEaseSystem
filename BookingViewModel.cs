using System;

namespace EventEaseSystem.Models.ViewModels
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public int VenueId { get; set; }
        public string VenueName { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; }
        public string BookingStatus { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
