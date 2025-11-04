using System.Collections.Generic;
using EventEaseSystem.Models;
using EventEaseSystem.Models.Filters;

namespace EventEaseSystem.Models.ViewModels
{
    public class EventIndexViewModel
    {
        public IEnumerable<Event> Events { get; set; }
        public EventFilter Filter { get; set; }
    }
}

