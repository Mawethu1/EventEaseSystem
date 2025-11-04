using System;

namespace EventEaseSystem.Models.Filters
{
    public class EventFilter
    {
        public string SearchTerm { get; set; }
        public string SortBy { get; set; }
        public int? VenueId { get; set; }
        public int? EventTypeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsAvailable { get; set; }
        public bool? IsFeatured { get; set; }
    }
}
