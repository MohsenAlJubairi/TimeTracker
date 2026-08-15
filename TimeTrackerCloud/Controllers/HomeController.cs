using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeTrackerCloud.Models;

namespace TimeTrackerCloud.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly TimeTrackerDbContext _context;

    public HomeController(TimeTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel();
        
        vm.TotalApps = await _context.Apps.CountAsync();
        vm.TotalSessions = await _context.Sessions.CountAsync();
        vm.ProductiveCategories = await _context.Categories.CountAsync(c => c.IsProductive);

        // Fetch all sessions with their process, app, and category
        var allSessions = await _context.Sessions
            .Join(_context.Processes, s => s.ProcessId, p => p.Id, (s, p) => new { s, p })
            .Join(_context.Apps, sp => sp.p.AppId, a => a.Id, (sp, a) => new { sp.s, sp.p, a })
            .GroupJoin(_context.Categories, spa => spa.a.CategoryId, c => c.Id, (spa, c) => new { spa.s, spa.p, spa.a, c })
            .SelectMany(x => x.c.DefaultIfEmpty(), (x, c) => new
            {
                SessionId = x.s.Id,
                Duration = x.s.DurationInSeconds,
                IsProductive = c != null ? (bool?)c.IsProductive : null,
                AppId = x.a.Id,
                AppName = x.a.DisplayName,
                AppIcon = x.a.IconBase64,
                CategoryColor = c != null ? c.HexColor : null,
                CategoryName = c != null ? c.CategoryName : null,
                StartTime = x.s.StartTimeUTC,
                EndTime = x.s.EndTimeUTC,
                WindowTitle = x.s.WindowTitle
            })
            .ToListAsync();

        // Calculate Pie Chart Data
        vm.TotalProductiveMinutes = allSessions.Where(x => x.IsProductive == true).Sum(x => x.Duration) / 60.0;
        vm.TotalNonProductiveMinutes = allSessions.Where(x => x.IsProductive == false).Sum(x => x.Duration) / 60.0;
        vm.TotalUncategorizedMinutes = allSessions.Where(x => x.IsProductive == null).Sum(x => x.Duration) / 60.0;

        // Calculate Bar Chart Data (Top 5 Apps by Duration)
        var topApps = allSessions
            .GroupBy(x => new { x.AppId, x.AppName, x.AppIcon, x.CategoryColor })
            .Select(g => new
            {
                g.Key.AppName,
                g.Key.AppIcon,
                g.Key.CategoryColor,
                TotalMinutes = g.Sum(x => x.Duration) / 60.0
            })
            .OrderByDescending(x => x.TotalMinutes)
            .Take(5)
            .ToList();

        foreach (var app in topApps)
        {
            vm.TopAppsLabels.Add(app.AppName);
            vm.TopAppsData.Add(Math.Round(app.TotalMinutes, 1));
            vm.TopAppsColors.Add(string.IsNullOrEmpty(app.CategoryColor) ? "#808080" : app.CategoryColor);
            vm.TopAppsIcons.Add(app.AppIcon);
        }

        // Calculate Activity Timeline Data (Last 7 Days)
        var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-6); // Including today
        
        // Group by Date in local time
        var dailyActivity = allSessions
            .Where(x => x.StartTime >= sevenDaysAgo)
            .GroupBy(x => x.StartTime.ToLocalTime().Date)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Duration) / 3600.0); // Total hours per day

        for (int i = 0; i < 7; i++)
        {
            var date = sevenDaysAgo.AddDays(i).ToLocalTime().Date;
            vm.ActivityLabels.Add(date.ToString("MMM dd"));
            vm.ActivityData.Add(dailyActivity.ContainsKey(date) ? Math.Round(dailyActivity[date], 1) : 0);
        }

        // Recent Sessions
        vm.RecentSessions = allSessions
            .OrderByDescending(x => x.StartTime)
            .Take(10)
            .Select(x => new SessionDetailedView
            {
                SessionId = x.SessionId,
                WindowTitle = x.WindowTitle,
                StartTimeUTC = x.StartTime,
                EndTimeUTC = x.EndTime,
                DurationInSeconds = x.Duration,
                AppName = x.AppName,
                AppIcon = x.AppIcon,
                CategoryName = string.IsNullOrEmpty(x.CategoryName) ? "Uncategorized" : x.CategoryName,
                CategoryColor = string.IsNullOrEmpty(x.CategoryColor) ? "#808080" : x.CategoryColor
            })
            .ToList();

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
