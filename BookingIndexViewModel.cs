using EventEaseSystem.Models;

public class BookingIndexViewModel
{
    public List<Booking> Bookings { get; set; }
    public List<Venue> Venues { get; set; }
    public string SearchString { get; set; }
    public int? SelectedVenueId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

