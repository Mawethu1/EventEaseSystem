using System;

namespace EventEaseSystem.Models
{
    public class EventFinancials
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal NetRevenue { get; set; }
        public int TotalBookings { get; set; }
        public int RefundedBookings { get; set; }
        public decimal AverageBookingValue { get; set; }
        public DateTime ReportDate { get; set; }
    }
}

