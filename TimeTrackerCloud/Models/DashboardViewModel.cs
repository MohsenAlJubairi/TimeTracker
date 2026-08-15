using System;
using System.Collections.Generic;

namespace TimeTrackerCloud.Models
{
    public class DashboardViewModel
    {
        public int TotalApps { get; set; }
        public int TotalSessions { get; set; }
        public int ProductiveCategories { get; set; }
        
        // Data for Pie Chart
        public double TotalProductiveMinutes { get; set; }
        public double TotalNonProductiveMinutes { get; set; }
        public double TotalUncategorizedMinutes { get; set; }
        
        // Data for Bar Chart (Top 5 Apps)
        public List<string> TopAppsLabels { get; set; } = new List<string>();
        public List<double> TopAppsData { get; set; } = new List<double>();
        public List<string> TopAppsColors { get; set; } = new List<string>();
        public List<string> TopAppsIcons { get; set; } = new List<string>();

        // Data for Activity Timeline (Last 7 Days)
        public List<string> ActivityLabels { get; set; } = new List<string>();
        public List<double> ActivityData { get; set; } = new List<double>();

        // Recent Sessions Table
        public List<SessionDetailedView> RecentSessions { get; set; } = new List<SessionDetailedView>();
    }

    public class SessionDetailedView
    {
        public Guid SessionId { get; set; }
        public string WindowTitle { get; set; }
        public DateTime StartTimeUTC { get; set; }
        public DateTime EndTimeUTC { get; set; }
        public int DurationInSeconds { get; set; }
        public string AppName { get; set; }
        public string AppIcon { get; set; }
        public string CategoryName { get; set; }
        public string CategoryColor { get; set; }
    }
}
