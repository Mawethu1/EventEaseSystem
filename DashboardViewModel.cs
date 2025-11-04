using System;
using System.Collections.Generic;
using EventEaseSystem.Models;

namespace EventEaseSystem.Models
{
    public class DashboardViewModel
    {
        // Statistics
        public int TotalVenues { get; set; }
        public int TotalEvents { get; set; }
        public int UpcomingBookings { get; set; }
        public decimal TotalRevenue { get; set; }

        // Charts Data
        public List<ChartPoint> BookingTrendData { get; set; } = new List<ChartPoint>();
        public List<ChartPoint> RevenueTrendData { get; set; } = new List<ChartPoint>();
        public List<VenueUsage> VenueUsageData { get; set; } = new List<VenueUsage>();

        // Quick Actions
        public QuickActions QuickActions { get; set; } = new QuickActions();

        // Recent Activity
        public List<RecentActivityItem> RecentActivity { get; set; } = new List<RecentActivityItem>();

        // Upcoming Events
        public List<Event> UpcomingEvents { get; set; } = new List<Event>();
    }

   
}