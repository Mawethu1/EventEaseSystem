using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models.Filters
{
    public class VenueFilter : BaseFilter
    {
        public string VenueName { get; set; }
        public string Location { get; set; }
        public string Capacity { get; set; }
        public bool? IsAvailable { get; set; }
        public bool? HasEvents { get; set; }
        public bool? IsFeatured { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? MinPrice { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? MaxPrice { get; set; }
        public string[] Amenities { get; set; }
        public string[] Facilities { get; set; }
        public string[] EventTypes { get; set; }
        [Range(1, 10)]
        public int? MinRating { get; set; }
        [Range(1, 10)]
        public int? MaxRating { get; set; }
    }
}
