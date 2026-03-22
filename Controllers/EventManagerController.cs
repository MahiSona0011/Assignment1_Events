
using Assignment1_Events.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment1.Controllers
{
    public class EventManagerController : Controller
    {
        private static readonly List<Event> _events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Title = "Career Fair",
                Date = new DateTime(2026, 2, 1),
                Location = "Gym"
            },
            new Event
            {
                Id = 2,
                Title = "Tech Talk",
                Date = new DateTime(2026, 2, 8),
                Location = "Auditorium"
            },
            new Event
            {
                Id = 3,
                Title = "Hack Night",
                Date = new DateTime(2026, 2, 15),
                Location = "Library"
            }
        };

        public IActionResult Index()
        {
            return View(_events);
        }

        public IActionResult Manage(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }

        [HttpPost]
        public IActionResult Manage(int id, Attendee attendee)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(attendee?.Name) &&
                !string.IsNullOrWhiteSpace(attendee?.Email))
            {
                ev.Attendees.Add(attendee);
                ViewData["Message"] = "Attendee registered!";
            }
            ViewData["Title"] = $"Manage Attendees - {ev.Title}";

            return View(ev);
        }
    }
}