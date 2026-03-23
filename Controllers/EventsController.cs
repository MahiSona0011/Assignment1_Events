using Assignment1_Events.Data;
using Assignment1_Events.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Assignment1_Events.Controllers
{
    [Route("events")]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly BlobStorageService _blob;

        public EventsController(ApplicationDbContext db, BlobStorageService blob)
        {
            _db = db;
            _blob = blob;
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
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View(new Event());
        }

        // POST /events/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event model, IFormFile? bannerFile)
        {
            if (!ModelState.IsValid) return View(model);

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
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST /events/{id}/edit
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
        [HttpGet("{id:int}/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST /events/{id}/delete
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
    }
}