using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TimeTrackerCloud.Models;

namespace TimeTrackerCloud.Controllers
{
    public class AppsController : Controller
    {
        private readonly TimeTrackerDbContext _context;

        public AppsController(TimeTrackerDbContext context)
        {
            _context = context;
        }

        // GET: Apps
        public async Task<IActionResult> Index()
        {
            var apps = await _context.Apps
                .GroupJoin(_context.Categories, a => a.CategoryId, c => c.Id, (a, c) => new { a, c })
                .SelectMany(x => x.c.DefaultIfEmpty(), (x, c) => new AppViewModel
                {
                    Id = x.a.Id,
                    DisplayName = x.a.DisplayName,
                    IconBase64 = x.a.IconBase64,
                    CategoryName = c != null ? c.CategoryName : "غير مصنف",
                    CategoryColor = c != null ? c.HexColor : "#808080",
                    UpdatedAtUTC = x.a.UpdatedAtUTC
                })
                .OrderByDescending(x => x.UpdatedAtUTC)
                .ToListAsync();

            return View(apps);
        }

        // GET: Apps/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var app = await _context.Apps.FindAsync(id);
            if (app == null) return NotFound();

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName", app.CategoryId);

            return View(app);
        }

        // POST: Apps/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,CategoryId")] App updatedApp)
        {
            if (id != updatedApp.Id) return NotFound();

            var app = await _context.Apps.FindAsync(id);
            if (app == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    app.CategoryId = updatedApp.CategoryId;
                    app.UpdatedAtUTC = DateTime.UtcNow; // Important for Sync Pull
                    _context.Update(app);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppExists(app.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(app);
        }

        private bool AppExists(Guid id)
        {
            return _context.Apps.Any(e => e.Id == id);
        }
    }

    public class AppViewModel
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public string IconBase64 { get; set; }
        public string CategoryName { get; set; }
        public string CategoryColor { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }
}
