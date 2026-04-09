using Assignment1_Events.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Assignment1_Events.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider services)
        {
            using var context = new ApplicationDbContext(
                services.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            //context.Database.EnsureCreated();

            string[] roles = { "Organizer", "Attendee" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var organizerEmail = "organizer@test.com";
            var organizerUser = await userManager.FindByEmailAsync(organizerEmail);

            if (organizerUser == null)
            {
                organizerUser = new IdentityUser
                {
                    UserName = organizerEmail,
                    Email = organizerEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(organizerUser, "Organizer123!");
                await userManager.AddToRoleAsync(organizerUser, "Organizer");
            }

            var attendeeEmail = "attendee@test.com";
            var attendeeUser = await userManager.FindByEmailAsync(attendeeEmail);

            if (attendeeUser == null)
            {
                attendeeUser = new IdentityUser
                {
                    UserName = attendeeEmail,
                    Email = attendeeEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(attendeeUser, "Attendee123!");
                await userManager.AddToRoleAsync(attendeeUser, "Attendee");
            }

            if (!context.Events.Any())
            {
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
                await context.SaveChangesAsync();

                context.Attendees.AddRange(
                    new Attendee { Name = "Alice Smith", Email = "alice@example.com", EventId = e1.Id },
                    new Attendee { Name = "Bob Jones", Email = "bob@example.com", EventId = e1.Id },
                    new Attendee { Name = "Carol Lee", Email = "carol@example.com", EventId = e2.Id },
                    new Attendee { Name = "Dan Patel", Email = "dan@example.com", EventId = e2.Id },
                    new Attendee { Name = "Eva Chen", Email = "eva@example.com", EventId = e3.Id },
                    new Attendee { Name = "Frank Kim", Email = "frank@example.com", EventId = e3.Id }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}