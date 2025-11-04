using System;

namespace EventEaseSystem.Models
{
    public class RecentActivityItem
    {
        public string Action { get; set; }
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }
        public string IconClass { get; set; }
        public string Color { get; set; }
    }
}
