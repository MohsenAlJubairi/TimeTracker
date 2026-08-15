using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TimeTrackerCloud.Models;

namespace TimeTrackerCloud.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly TimeTrackerDbContext _context;

        public CategoriesController(TimeTrackerDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderByDescending(c => c.UpdatedAtUTC)
                .ToListAsync();
            return View(categories);
        }

    }
}
