using System;
using EventEaseSystem.Models;

namespace EventEaseSystem.Models.ViewModels
{
    public class EventCreateViewModel
    {
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public decimal Price { get; set; }
        public int VenueId { get; set; }
        public int EventTypeId { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsFeatured { get; set; }
        public int MaxCapacity { get; set; }
        public IEnumerable<Venue> Venues { get; set; }
        public IEnumerable<EventType> EventTypes { get; set; }
    }
}
