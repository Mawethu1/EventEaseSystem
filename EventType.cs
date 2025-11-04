using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models
{
    public class EventType
    {
        [Key]
        public int TypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string EventTypeName { get; set; } = string.Empty;

        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }
}