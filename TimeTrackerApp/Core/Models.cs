using System;

namespace TimeTracker.Core.Models
{
    // ==========================================
    // 1. جدول الجلسات (Sessions)
    // ==========================================
    public class Session
    {
        public Guid Id { get; set; }
        public Guid ProcessId { get; set; }
        public string WindowTitle { get; set; }
        public DateTime StartTimeUTC { get; set; }
        public DateTime EndTimeUTC { get; set; }

        // هذا العمود Computed في قاعدة البيانات، نستخدمه للقراءة
        public int DurationInSeconds { get; set; }
        public bool IsSynced { get; set; }
    }

    // ==========================================
    // 2. جدول التطبيقات (Apps)
    // ==========================================
    public class App
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public Guid? CategoryId { get; set; } // Nullable لأنه قد لا ينتمي لفئة
        public string IconBase64 { get; set; }
        public bool IsSynced { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }

    // ==========================================
    // 3. جدول العمليات (Processes)
    // ==========================================
    public class TrackedProcess
    {
        public Guid Id { get; set; }
        public string ProcessName { get; set; }
        public Guid AppId { get; set; }
        public bool IsSynced { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }

    // ==========================================
    // 4. جدول الفئات (Categories)
    // ==========================================
    public class Category
    {
        public Guid Id { get; set; }
        public string CategoryName { get; set; }
        public string HexColor { get; set; }
        public bool IsProductive { get; set; }
        public bool IsSynced { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }

    // ==========================================
    // 5. جدول المستثنيات (IgnoredProcesses)
    // ==========================================
    public class IgnoredProcess
    {
        public string ProcessName { get; set; }
        public bool IsSynced { get; set; }
        public bool IsDeleted { get; set; }
    }

    // ==========================================
    // 6. جدول الإعدادات (Settings)
    // ==========================================
    public class Setting
    {
        public string SettingKey { get; set; }
        public string SettingValue { get; set; }
    }

    // ==========================================
    // 7. كلاسات مساعدة للعروض (View Models)
    // هذه الكلاسات ضرورية لاستقبال البيانات المدمجة من الـ Views
    // ==========================================

    public class AppWithCategoryView
    {
        public Guid AppId { get; set; }
        public string AppName { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string HexColor { get; set; }
        public string IconBase64 { get; set; }
        public bool AppIsSynced { get; set; }
        public DateTime AppUpdatedAtUTC { get; set; }
    }

    public class SessionDetailedView
    {
        public Guid SessionId { get; set; }
        public Guid ProcessId { get; set; }
        public string ProcessName { get; set; }
        public Guid AppId { get; set; }
        public string AppName { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string HexColor { get; set; }
        public string IconBase64 { get; set; }
        public string WindowTitle { get; set; }
        public DateTime StartTimeUTC { get; set; }
        public DateTime EndTimeUTC { get; set; }
        public int DurationInSeconds { get; set; }
        public bool SessionIsSynced { get; set; }
    }

    public class DailyUsageView
    {
        public Guid AppId { get; set; }
        public string AppName { get; set; }
        public string CategoryName { get; set; }
        public string HexColor { get; set; }
        public string IconBase64 { get; set; }
        public double TotalMinutes { get; set; }
        public int TotalSessionsCount { get; set; }
    }
}
