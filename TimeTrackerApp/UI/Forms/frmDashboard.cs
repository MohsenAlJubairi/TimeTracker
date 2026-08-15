using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media; // للتعامل مع ألوان WPF
using System.Windows.Media.Imaging;
using System.Linq;
using TimeTrackerApp.Data.Repositories;
using TimeTracker.Core.Models;

namespace TimeTrackerApp
{
    public partial class frmDashboard : Form
    {
        private SessionsRepo _sessionsRepo;

        public frmDashboard()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            _sessionsRepo = new SessionsRepo();
            
            // إعداد الوضع الليلي
            ApplyTheme(ThemeManager.IsDarkMode);
            ThemeManager.ThemeChanged += ApplyTheme;
            this.FormClosed += (s, e) => ThemeManager.ThemeChanged -= ApplyTheme;
        }

        private void ApplyTheme(bool isDark)
        {
            this.BackColor = isDark ? System.Drawing.Color.Black : System.Drawing.Color.FromArgb(250, 250, 252);
        }

        private void BtnNavSettings_Click(object sender, EventArgs e)
        {
            var frm = new frmCategoriesAndApps();
            frm.ShowDialog();
        }

        // =========================================
        // دوال مساعدة
        // =========================================
        private ImageSource GetImageSourceFromBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return null;
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64);
                using (var ms = new System.IO.MemoryStream(imageBytes))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = ms;
                    bitmap.EndInit();
                    bitmap.Freeze(); // مهم لمنع الأخطاء المتعلقة بالـ Threads في WPF
                    return bitmap;
                }
            }
            catch { return null; }
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            // جلب البيانات من الداتا بيس لليوم الحالي (تم النقل لأعلى للوصول المبكر)
            DateTime startOfDayUTC = DateTime.UtcNow.Date;
            DateTime endOfDayUTC = startOfDayUTC.AddDays(1);
            var allSessionsToday = _sessionsRepo.GetAllFromTo(startOfDayUTC, endOfDayUTC);

            // =========================================
            // 1. التحكم في كارت الوقت (ctrlTotelTrackerTimeCard1)
            // =========================================
            double totalSecondsToday = allSessionsToday.Sum(s => s.DurationInSeconds);
            var tsTotal = TimeSpan.FromSeconds(totalSecondsToday);
            ctrlTotelTrackerTimeCard1.TitleText = "Total Tracked Time";
            ctrlTotelTrackerTimeCard1.TimeValue = tsTotal.TotalHours >= 1 ? $"{(int)tsTotal.TotalHours}h {tsTotal.Minutes}m" : $"{tsTotal.Minutes}m {tsTotal.Seconds}s";

            // =========================================
            // 2. كارت الإنتاجية لآخر 7 أيام (ctrlProductivityTrendCard1)
            // =========================================
            var allCategories = new CategoriesRepo().GetAll();
            DateTime trendStartDate = endOfDayUTC.AddDays(-7);
            var last7DaysSessions = _sessionsRepo.GetAllFromTo(trendStartDate, endOfDayUTC);

            List<double> trendPercentages = new List<double>();
            List<string> trendDays = new List<string>();

            for (int i = 6; i >= 0; i--)
            {
                DateTime dayDate = endOfDayUTC.AddDays(-1 - i).Date; // Local date logic
                trendDays.Add(dayDate.ToString("ddd"));

                // تجميع بيانات هذا اليوم
                var daySessions = last7DaysSessions.Where(s => s.StartTimeUTC.ToLocalTime().Date == dayDate).ToList();
                double dailyTotalSecs = daySessions.Sum(s => s.DurationInSeconds);
                
                // حساب الثواني المنتجة
                double dailyProductiveSecs = 0;
                foreach(var s in daySessions)
                {
                    var cat = allCategories.FirstOrDefault(c => c.CategoryName == s.CategoryName);
                    if (cat != null && cat.IsProductive)
                    {
                        dailyProductiveSecs += s.DurationInSeconds;
                    }
                }
                
                double percent = dailyTotalSecs > 0 ? (dailyProductiveSecs / dailyTotalSecs) * 100.0 : 0;
                trendPercentages.Add(percent);
            }

            ctrlProductivityTrendCard1.DrawGraph(trendPercentages, trendDays);
            ctrlQuickActionsCard1.CardTitle = "Quick Actions";

            // تجهيز قائمة الأزرار للكارت الثاني
            var actionsData = new ObservableCollection<QuickActionItem>();

            // زر الإخفاء إلى شريط المهام (Hide to Tray)
            actionsData.Add(new QuickActionItem
            {
                LabelText = "Hide App",
                IconPath = "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M12,20A8,8 0 0,1 4,12A8,8 0 0,1 12,4A8,8 0 0,1 20,12A8,8 0 0,1 12,20M16,11H8V13H16V11Z", // Minimize icon
                ActionCommand = new ActionCommand(() => 
                {
                    var mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
                    if (mainForm != null) mainForm.HideApp();
                })
            });

            // زر المزامنة السحابية (Sync to Cloud)
            actionsData.Add(new QuickActionItem
            {
                LabelText = "Sync Data",
                IconPath = "M19.35 10.04C18.67 6.59 15.64 4 12 4C9.11 4 6.6 5.64 5.35 8.04C2.34 8.36 0 10.91 0 14C0 17.31 2.69 20 6 20H19C21.76 20 24 17.76 24 15C24 12.36 21.95 10.22 19.35 10.04Z", // Cloud icon
                ActionCommand = new ActionCommand(async () => 
                {
                    var mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
                    if (mainForm != null) 
                    {
                        mainForm.ShowNotification("Sync Started", "Syncing data to cloud...");
                        try 
                        {
                            bool success = await new TimeTrackerApp.Core.SyncService().PerformSyncAsync();
                            if (success)
                                mainForm.ShowNotification("Sync Successful", "Data synced to cloud successfully.");
                            else
                                mainForm.ShowNotification("Sync Failed", "No data to sync or sync failed.");
                        } 
                        catch (Exception ex)
                        {
                            mainForm.ShowNotification("Sync Error", "An error occurred during sync: " + ex.Message);
                        }
                    }
                })
            });

            // إسناد البيانات للكارت
            ctrlQuickActionsCard1.ActionsSource = actionsData;



            // =========================================
            // 3. التحكم في كارت التطبيق الأعلى (ctrlTopAppCard1)
            // =========================================
            var topApps = allSessionsToday
                .GroupBy(s => !string.IsNullOrEmpty(s.AppName) ? s.AppName : s.ProcessName)
                .Select(g => new { 
                    AppName = g.Key, 
                    IconBase64 = g.FirstOrDefault(x => !string.IsNullOrEmpty(x.IconBase64))?.IconBase64, 
                    TotalSeconds = g.Sum(x => x.DurationInSeconds) 
                })
                .OrderByDescending(x => x.TotalSeconds)
                .Take(2)
                .ToList();

            if (topApps.Count > 0)
            {
                var app1 = topApps[0];
                var tsTopApp = TimeSpan.FromSeconds(app1.TotalSeconds);
                ctrlTopAppCard1.CardTitle = app1.AppName;
                ctrlTopAppCard1.TimeValue = tsTopApp.TotalHours >= 1 ? $"{(int)tsTopApp.TotalHours}h {tsTopApp.Minutes}m" : $"{tsTopApp.Minutes}m";
                ctrlTopAppCard1.AppIconSource = GetImageSourceFromBase64(app1.IconBase64);
            }
            else
            {
                ctrlTopAppCard1.CardTitle = "Top App";
                ctrlTopAppCard1.TimeValue = "0h 0m";
            }

            // =========================================
            // 4. التحكم في كارت التطبيق الثاني الأكثر استخداماً (ctrlTopAppCard2)
            // =========================================
            if (topApps.Count > 1)
            {
                var app2 = topApps[1];
                var tsTopApp2 = TimeSpan.FromSeconds(app2.TotalSeconds);
                ctrlTopAppCard2.CardTitle = app2.AppName;
                ctrlTopAppCard2.TimeValue = tsTopApp2.TotalHours >= 1 ? $"{(int)tsTopApp2.TotalHours}h {tsTopApp2.Minutes}m" : $"{tsTopApp2.Minutes}m";
                ctrlTopAppCard2.AppIconSource = GetImageSourceFromBase64(app2.IconBase64);
            }
            else
            {
                ctrlTopAppCard2.CardTitle = "2nd Top App";
                ctrlTopAppCard2.TimeValue = "0h 0m";
                ctrlTopAppCard2.AppIconSource = null;
            }

            // =========================================
            // 5. إحصائيات الاستخدام اليومي (ctrlDailyUsageStatisticsCard1)
            // =========================================
            var usageData = new ObservableCollection<UsageBarItem>();
            int[] hours = { 6, 8, 10, 12, 14, 16, 18, 20, 22, 0 };
            foreach (var h in hours)
            {
                double totalSecs = allSessionsToday
                    .Where(s => {
                        var localTime = s.StartTimeUTC.ToLocalTime();
                        return localTime.Hour == h || localTime.Hour == (h == 24 ? 1 : h + 1);
                    })
                    .Sum(s => s.DurationInSeconds);
                    
                double height = (totalSecs / 7200.0) * 90.0; // 2 hours max = 90 pixels
                if (height > 90) height = 90;
                if (height < 0) height = 0;
                
                usageData.Add(new UsageBarItem { 
                    Label = h == 0 ? "00" : h.ToString("00"), 
                    HeightValue = height 
                });
            }
            ctrlDailyUsageStatisticsCard1.ChartData = usageData;

            // =========================================
            // 6. تفصيل الفئات (ctrlCategoryBreakdownCard1)
            // =========================================
            var dailyUsageRaw = _sessionsRepo.GetDailyUsage(startOfDayUTC, endOfDayUTC);
            var categoryGroups = dailyUsageRaw
                .GroupBy(d => string.IsNullOrEmpty(d.CategoryName) ? "Uncategorized" : d.CategoryName)
                .Select(g => new 
                {
                    CategoryName = g.Key,
                    TotalMinutes = g.Sum(x => x.TotalMinutes),
                    HexColor = g.FirstOrDefault(x => !string.IsNullOrEmpty(x.HexColor))?.HexColor ?? "#808080"
                })
                .OrderByDescending(x => x.TotalMinutes)
                .Take(4)
                .ToList();

            double totalMinutesAll = categoryGroups.Sum(x => x.TotalMinutes);
            var categoryData = new ObservableCollection<CategoryBreakdownItem>();

            foreach(var c in categoryGroups)
            {
                double percentage = totalMinutesAll > 0 ? (c.TotalMinutes / totalMinutesAll) * 100 : 0;
                categoryData.Add(new CategoryBreakdownItem 
                {
                    CategoryName = c.CategoryName,
                    PercentageText = $"{Math.Round(percentage)}%",
                    ProgressBarWidth = percentage * 2.2, // تقريب بصري لطول شريط التقدم
                    HexColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c.HexColor))
                });
            }
            ctrlCategoryBreakdownCard1.Categories = categoryData;

            // =========================================
            // 7. الجلسات الأخيرة (التطبيقات الأخيرة)
            // =========================================
            var recentAppsGrouped = allSessionsToday
                .GroupBy(s => new { AppName = !string.IsNullOrEmpty(s.AppName) ? s.AppName : s.ProcessName, Icon = s.IconBase64 })
                .Select(g => new 
                { 
                    AppName = g.Key.AppName, 
                    IconBase64 = g.Key.Icon, 
                    TotalSeconds = g.Sum(x => x.DurationInSeconds),
                    LastActive = g.Max(x => x.StartTimeUTC).ToLocalTime()
                })
                .OrderByDescending(x => x.LastActive)
                .Take(4)
                .ToList();

            var recentItems = new ObservableCollection<RecentSessionItem>();
            foreach (var app in recentAppsGrouped)
            {
                var ts = TimeSpan.FromSeconds(app.TotalSeconds);
                
                recentItems.Add(new RecentSessionItem
                {
                    AppIconSource = GetImageSourceFromBase64(app.IconBase64),
                    AppName = app.AppName,
                    SessionTitle = $"{app.LastActive:hh:mm tt}", // Last active time
                    DurationText = ts.TotalHours >= 1 ? $"{(int)ts.TotalHours}h {ts.Minutes}m" : $"{ts.Minutes}m",
                    SecondsText = $"{app.TotalSeconds}s",
                    TimeText = "Today"
                });
            }
            ctrlRecentSessionsCard1.Sessions = recentItems;
        }

        public class ActionCommand : ICommand
        {
            private readonly Action _action;
            public ActionCommand(Action action) => _action = action;
            public void Execute(object parameter) => _action();
            public bool CanExecute(object parameter) => true;
            public event EventHandler CanExecuteChanged { add { } remove { } }
        }
    }
}