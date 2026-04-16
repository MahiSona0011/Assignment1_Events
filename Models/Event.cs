using Assignment1_Events.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Assignment1_Events.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        public string Location { get; set; } = "";

        // Store the banner link here (SAS URL is fine)
        public string BannerUrl { get; set; } = "";

        public string OrganizerUserId { get; set; } = "";

        public List<Attendee> Attendees { get; set; } = new List<Attendee>();
    }
}