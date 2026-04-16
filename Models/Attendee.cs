using Assignment1_Events.Models;
using System.ComponentModel.DataAnnotations;

namespace Assignment1_Events.Models
{
    public class Attendee
    {
        [Key]
        public string Id { get; set; } = System.Guid.NewGuid().ToString("N");

        [Required]
        public string Name { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        public string UserId { get; set; } = "";

        public int EventId { get; set; }

        public Event? Event { get; set; }
    }
}