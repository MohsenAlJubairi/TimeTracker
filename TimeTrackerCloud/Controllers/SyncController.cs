using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeTrackerCloud.Models;
using System.Text.Json;

namespace TimeTrackerCloud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SyncController : ControllerBase
    {
        private readonly TimeTrackerDbContext _context;

        public SyncController(TimeTrackerDbContext context)
        {
            _context = context;
        }

        [HttpPost("push")]
        public async Task<IActionResult> Push([FromBody] SyncPayload payload)
        {
            if (payload == null) return BadRequest("Invalid payload.");

            // 2. Sync Categories
            if (payload.Categories != null)
            {
                foreach (var cat in payload.Categories)
                {
                    var existing = await _context.Categories.FindAsync(cat.Id);
                    if (existing == null)
                    {

                        _context.Categories.Add(cat);
                    }
                    else if (cat.UpdatedAtUTC > existing.UpdatedAtUTC)
                    {
                        existing.CategoryName = cat.CategoryName;
                        existing.HexColor = cat.HexColor;
                        existing.IsProductive = cat.IsProductive;
                        existing.UpdatedAtUTC = cat.UpdatedAtUTC;

                    }
                }
            }

            // 3. Sync Apps
            if (payload.Apps != null)
            {
                foreach (var app in payload.Apps)
                {
                    var existing = await _context.Apps.FindAsync(app.Id);
                    if (existing == null)
                    {

                        _context.Apps.Add(app);
                    }
                    else if (app.UpdatedAtUTC > existing.UpdatedAtUTC)
                    {
                        existing.DisplayName = app.DisplayName;
                        existing.CategoryId = app.CategoryId;
                        existing.IconBase64 = app.IconBase64;
                        existing.UpdatedAtUTC = app.UpdatedAtUTC;

                    }
                }
            }
            
            // 4. Sync Processes
            if (payload.Processes != null)
            {
                foreach (var proc in payload.Processes)
                {
                    var existing = await _context.Processes.FindAsync(proc.Id);
                    if (existing == null)
                    {

                        _context.Processes.Add(proc);
                    }
                    else if (proc.UpdatedAtUTC > existing.UpdatedAtUTC)
                    {
                        existing.ProcessName = proc.ProcessName;
                        existing.AppId = proc.AppId;
                        existing.UpdatedAtUTC = proc.UpdatedAtUTC;

                    }
                }
            }

            // 5. Sync Sessions (Sessions usually aren't updated, only inserted)
            if (payload.Sessions != null)
            {
                foreach (var session in payload.Sessions)
                {
                    var existing = await _context.Sessions.FindAsync(session.Id);
                    if (existing == null)
                    {

                        _context.Sessions.Add(session);
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Push sync completed." });
        }

        [HttpGet("pull")]
        public async Task<IActionResult> Pull([FromQuery] DateTime lastSyncUTC)
        {
            var payload = new SyncPayload
            {
                Categories = await _context.Categories.Where(c => c.UpdatedAtUTC > lastSyncUTC).ToListAsync(),
                Apps = await _context.Apps.Where(a => a.UpdatedAtUTC > lastSyncUTC).ToListAsync(),
                Processes = await _context.Processes.Where(p => p.UpdatedAtUTC > lastSyncUTC).ToListAsync()
                // Sessions typically sync from Local -> Cloud, not Cloud -> Local (unless we have multiple PCs)
            };

            return Ok(payload);
        }
    }

    public class SyncPayload
    {
        public List<Category> Categories { get; set; }
        public List<App> Apps { get; set; }
        public List<TrackedProcess> Processes { get; set; }
        public List<Session> Sessions { get; set; }
        public List<IgnoredProcess> IgnoredProcesses { get; set; }
    }
}
