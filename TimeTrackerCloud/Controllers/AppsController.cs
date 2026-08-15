using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TimeTrackerCloud.Models;

namespace TimeTrackerCloud.Controllers
{
    [Authorize]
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
