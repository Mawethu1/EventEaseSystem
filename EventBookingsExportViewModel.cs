using System.Collections.Generic;
using EventEaseSystem.Models;

namespace EventEaseSystem.Models.ViewModels
{
    public class EventBookingsExportViewModel
    {
        public Event Event { get; set; }
        public IEnumerable<Booking> Bookings { get; set; }
    }
}
