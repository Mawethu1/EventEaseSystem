using System;

namespace EventEaseSystem.Models
{
    public class EventStatistics
    {
        public int TotalBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int PendingBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageRevenue { get; set; }
        public DateTime LastBookingDate { get; set; }
        public int UniqueCustomers { get; set; }
    }
}
