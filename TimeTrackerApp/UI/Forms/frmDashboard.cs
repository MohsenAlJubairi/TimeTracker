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
            ctrlTotelTrackerTimeCard1.CardBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4D977A"));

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

            // زر الفئات
            actionsData.Add(new QuickActionItem
            {
                LabelText = "Categories",
                IconPath = "M11,13.5V21.5H3V13.5H11M12,2L17.5,11H6.5L12,2M17.5,13C20,13 22,15 22,17.5C22,20 20,22 17.5,22C15,22 13,20 13,17.5C13,15 15,13 17.5,13Z",
                ActionCommand = new ActionCommand(() => MessageBox.Show("فتح الفئات"))
            });

            // زر الإعدادات
            actionsData.Add(new QuickActionItem
            {
                LabelText = "Settings",
                IconPath = "M12,15.5A3.5,3.5 0 0,1 8.5,12A3.5,3.5 0 0,1 12,8.5A3.5,3.5 0 0,1 15.5,12A3.5,3.5 0 0,1 12,15.5M19.43,12.97C19.47,12.65 19.5,12.33 19.5,12C19.5,11.67 19.47,11.35 19.43,11.03L21.54,9.37C21.73,9.22 21.78,8.95 21.66,8.73L19.66,5.27C19.54,5.05 19.27,4.97 19.05,5.05L16.56,6.05C16.04,5.65 15.48,5.32 14.87,5.07L14.5,2.42C14.46,2.18 14.25,2 14,2H10C9.75,2 9.54,2.18 9.5,2.42L9.13,5.07C8.52,5.32 7.96,5.65 7.44,6.05L4.95,5.05C4.73,4.97 4.46,5.05 4.34,5.27L2.34,8.73C2.21,8.95 2.27,9.22 2.46,9.37L4.57,11.03C4.53,11.35 4.5,11.67 4.5,12C4.5,12.33 4.53,12.65 4.57,12.97L2.46,14.63C2.27,14.78 2.21,15.05 2.34,15.27L4.34,18.73C4.46,18.95 4.73,19.03 4.95,18.95L7.44,17.95C7.96,18.35 8.52,18.68 9.13,18.93L9.5,21.58C9.54,21.82 9.75,22 10,22H14C14.25,22 14.46,21.82 14.5,21.58L14.87,18.93C15.48,18.68 16.04,18.35 16.56,17.95L19.05,18.93C19.27,19.03 19.54,18.95 19.66,18.73L21.66,15.27C21.78,15.05 21.73,14.78 21.54,14.63L19.43,12.97Z",
                ActionCommand = new ActionCommand(() => MessageBox.Show("فتح الإعدادات"))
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