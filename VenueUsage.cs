using System;
using EventEaseSystem.Models;

namespace EventEaseSystem.Models
{
    public class VenueUsage
    {
        public Venue Venue { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
