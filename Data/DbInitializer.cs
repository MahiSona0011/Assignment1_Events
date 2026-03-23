using Assignment1_Events.Data;
using Assignment1_Events.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace Assignment1_Events.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider services)
        {
            using var context = new ApplicationDbContext(
                services.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            context.Database.EnsureCreated();

            if (context.Events.Any())
                return;

            var e1 = new Event
            {
                Title = "Routing Workshop",
                Description = "Learn attribute routing and MVC patterns.",
                Date = DateTime.Now.AddDays(7),
                Location = "Algonquin College - T Building",
                BannerUrl = ""
            };

            var e2 = new Event
            {
                Title = "Tech Conference 2026",
                Description = "A full-day conference about cloud, AI, and enterprise apps.",
                Date = DateTime.Now.AddDays(17),
                Location = "Ottawa Convention Centre",
                BannerUrl = ""
            };

            var e3 = new Event
            {
                Title = "EF Core Bootcamp",
                Description = "Hands-on EF Core CRUD + migrations.",
                Date = DateTime.Now.AddDays(27),
                Location = "Online",
                BannerUrl = ""
            };

            context.Events.AddRange(e1, e2, e3);
            context.SaveChanges();

            context.Attendees.AddRange(
                new Attendee { Name = "Alice Smith", Email = "alice@example.com", EventId = e1.Id },
                new Attendee { Name = "Bob Jones", Email = "bob@example.com", EventId = e1.Id },

                new Attendee { Name = "Carol Lee", Email = "carol@example.com", EventId = e2.Id },
                new Attendee { Name = "Dan Patel", Email = "dan@example.com", EventId = e2.Id },

                new Attendee { Name = "Eva Chen", Email = "eva@example.com", EventId = e3.Id },
                new Attendee { Name = "Frank Kim", Email = "frank@example.com", EventId = e3.Id }
            );

            context.SaveChanges();
        }
    }
}