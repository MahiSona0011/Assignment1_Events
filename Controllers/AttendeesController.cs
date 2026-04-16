using Assignment1_Events.Data;
using Assignment1_Events.Models;
using Assignment1_Events.Data;
using Assignment1_Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment1_Events.Controllers
{
    using Microsoft.AspNetCore.Authorization;

    [Authorize(Roles = "Organizer")]
    [Route("events/{eventId:int}/attendees")]
    public class AttendeesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AttendeesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /events/{eventId}/attendees
        [HttpGet("")]
        public async Task<IActionResult> Index(int eventId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null) return NotFound();

            ViewData["EventTitle"] = ev.Title;
            ViewData["EventId"] = eventId;

            var attendees = await _db.Attendees
                .Where(a => a.EventId == eventId)
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(attendees);
        }

        // GET /events/{eventId}/attendees/create
        [HttpGet("create")]
        public async Task<IActionResult> Create(int eventId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null) return NotFound();

            ViewData["EventTitle"] = ev.Title;
            ViewData["EventId"] = eventId;

            return View(new Attendee { EventId = eventId });
        }

        // POST /events/{eventId}/attendees/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int eventId, Attendee model)
        {
            model.EventId = eventId;

            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["EventTitle"] = ev.Title;
                ViewData["EventId"] = eventId;
                return View(model);
            }

            _db.Attendees.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { eventId });
        }

        // GET /events/{eventId}/attendees/{id}/edit
        [HttpGet("{id}/edit")]
        public async Task<IActionResult> Edit(int eventId, string id)
        {
            var attendee = await _db.Attendees.FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);
            if (attendee == null) return NotFound();

            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            ViewData["EventTitle"] = ev?.Title ?? "";
            ViewData["EventId"] = eventId;

            return View(attendee);
        }

        // POST /events/{eventId}/attendees/{id}/edit
        [HttpPost("{id}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int eventId, string id, Attendee model)
        {
            if (id != model.Id) return BadRequest();

            var attendee = await _db.Attendees.FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);
            if (attendee == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["EventId"] = eventId;
                return View(model);
            }

            attendee.Name = model.Name;
            attendee.Email = model.Email;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { eventId });
        }

        // GET /events/{eventId}/attendees/{id}/delete
        [HttpGet("{id}/delete")]
        public async Task<IActionResult> Delete(int eventId, string id)
        {
            var attendee = await _db.Attendees.FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);
            if (attendee == null) return NotFound();

            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            ViewData["EventTitle"] = ev?.Title ?? "";
            ViewData["EventId"] = eventId;

            return View(attendee);
        }

        // POST /events/{eventId}/attendees/{id}/delete
        [HttpPost("{id}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int eventId, string id)
        {
            var attendee = await _db.Attendees.FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);
            if (attendee == null) return NotFound();

            _db.Attendees.Remove(attendee);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { eventId });
        }
    }
}