using Assignment1_Events.Data;
using Assignment1_Events.Hubs;
using Assignment1_Events.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment1_Events.Controllers
{
    [Route("events")]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly BlobStorageService _blob;
        private readonly IHubContext<EventHub> _hubContext;
        private readonly UserManager<IdentityUser> _userManager;

        public EventsController(
            ApplicationDbContext db,
            BlobStorageService blob,
            IHubContext<EventHub> hubContext,
            UserManager<IdentityUser> userManager)
        {
            _db = db;
            _blob = blob;
            _hubContext = hubContext;
            _userManager = userManager;
        }

        // GET /events
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var events = await _db.Events.ToListAsync();
            return View(events);
        }

        // GET /events/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _db.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();
            return View(ev);
        }

        // GET /events/create
        [Authorize(Roles = "Organizer")]
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View(new Event());
        }

        // POST /events/create
        [Authorize(Roles = "Organizer")]
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event model, IFormFile? bannerFile)
        {
            if (!ModelState.IsValid) return View(model);

            model.OrganizerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            if (bannerFile != null && bannerFile.Length > 0)
            {
                using var stream = bannerFile.OpenReadStream();
                model.BannerUrl = await _blob.UploadAsync(stream, bannerFile.FileName, bannerFile.ContentType);
            }

            _db.Events.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET /events/{id}/edit
        [Authorize(Roles = "Organizer")]
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            return View(ev);
        }

        // POST /events/{id}/edit
        [Authorize(Roles = "Organizer")]
        [HttpPost("{id:int}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event model, IFormFile? bannerFile)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            ev.Title = model.Title;
            ev.Description = model.Description;
            ev.Date = model.Date;
            ev.Location = model.Location;

            if (bannerFile != null && bannerFile.Length > 0)
            {
                using var stream = bannerFile.OpenReadStream();
                ev.BannerUrl = await _blob.UploadAsync(stream, bannerFile.FileName, bannerFile.ContentType);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = ev.Id });
        }

        // GET /events/{id}/delete
        [Authorize(Roles = "Organizer")]
        [HttpGet("{id:int}/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            return View(ev);
        }

        // POST /events/{id}/delete
        [Authorize(Roles = "Organizer")]
        [HttpPost("{id:int}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST /events/{id}/register
        [Authorize]
        [HttpPost("{id:int}/register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int id)
        {
            var ev = await _db.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            bool alreadyRegistered = await _db.Attendees
                .AnyAsync(a => a.EventId == id && a.UserId == userId);

            if (alreadyRegistered)
            {
                TempData["Message"] = "You are already registered for this event.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var user = await _userManager.GetUserAsync(User);
            string email = user?.Email ?? User.Identity?.Name ?? "unknown@email.com";
            string name = user?.UserName ?? email;

            var attendee = new Attendee
            {
                Name = name,
                Email = email,
                UserId = userId,
                EventId = id
            };

            _db.Attendees.Add(attendee);
            await _db.SaveChangesAsync();

            var updatedAttendees = await _db.Attendees
                .Where(a => a.EventId == id)
                .OrderBy(a => a.Name)
                .Select(a => new { a.Name, a.Email })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{id}")
                .SendAsync("AttendeeUpdated", updatedAttendees.Count, updatedAttendees);

            if (!string.IsNullOrWhiteSpace(ev.OrganizerUserId))
            {
                await _hubContext.Clients.Group($"organizer-{ev.OrganizerUserId}")
                    .SendAsync("OrganizerNotification", $"{email} just registered for your {ev.Title}.");
            }

            //TempData["Message"] = "Registered successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST /events/{id}/unregister
        [Authorize]
        [HttpPost("{id:int}/unregister")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unregister(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var attendee = await _db.Attendees
                .FirstOrDefaultAsync(a => a.EventId == id && a.UserId == userId);

            if (attendee == null)
            {
                TempData["Message"] = "You are not registered for this event.";
                return RedirectToAction(nameof(Details), new { id });
            }

            _db.Attendees.Remove(attendee);
            await _db.SaveChangesAsync();

            var updatedAttendees = await _db.Attendees
                .Where(a => a.EventId == id)
                .OrderBy(a => a.Name)
                .Select(a => new { a.Name, a.Email })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{id}")
                .SendAsync("AttendeeUpdated", updatedAttendees.Count, updatedAttendees);

           // TempData["Message"] = "Unregistered successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}