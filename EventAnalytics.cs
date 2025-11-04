using System;

namespace EventEaseSystem.Models
{
    public class EventAnalytics
    {
        public int DailyBookings { get; set; }
        public decimal DailyRevenue { get; set; }
        public double BookingRate { get; set; }
        public double CustomerSatisfaction { get; set; }
        public int AverageBookingLeadTime { get; set; }
        public double CapacityUtilization { get; set; }
        public DateTime AnalysisDate { get; set; }
    }
}
