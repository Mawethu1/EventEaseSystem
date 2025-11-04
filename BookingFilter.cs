using System;
using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models.Filters
{
    public class BookingFilter : BaseFilter
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string EventName { get; set; }
        public string VenueName { get; set; }
        [Range(typeof(DateTime), "2000-01-01", "2099-12-31")]
        public DateTime? BookingDateStart { get; set; }
        [Range(typeof(DateTime), "2000-01-01", "2099-12-31")]
        public DateTime? BookingDateEnd { get; set; }
        [Range(typeof(DateTime), "2000-01-01", "2099-12-31")]
        public DateTime? EventDateStart { get; set; }
        [Range(typeof(DateTime), "2000-01-01", "2099-12-31")]
        public DateTime? EventDateEnd { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? MinPrice { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? MaxPrice { get; set; }
        public string Status { get; set; }
        public bool? IsPaid { get; set; }
        public bool? HasInvoice { get; set; }
        public bool? HasReminder { get; set; }
    }
}
