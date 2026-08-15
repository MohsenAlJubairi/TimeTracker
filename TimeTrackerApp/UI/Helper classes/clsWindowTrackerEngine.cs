using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using TimeTracker.Core.Models;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    public class clsWindowTrackerEngine : IDisposable
    {
        private readonly SessionsRepo _sessionsRepo;
        private readonly TrackedProcessesRepo _processesRepo;
        private readonly IgnoredProcessesRepo _ignoredRepo;

        public event Action<string, string> OnNotification;
        public static event Action OnDataUpdated;
        private System.Threading.Timer _notificationTimer;
        private bool _hasNotifiedCurrentSession = false;

        private IntPtr _hookId = IntPtr.Zero;
        private clsNativeMethods.WinEventDelegate _winEventProc;

        // =========================================================================
        // متغيرات الرام (RAM) لحفظ حالة النافذة الحالية (KISS Principle)
        // يتم الاحتفاظ بها في الذاكرة لتسريع المقارنة وتقليل الضغط على الداتا بيز
        // =========================================================================
        private string _currentProcessName = string.Empty;
        private string _currentWindowTitle = string.Empty;
        private DateTime _sessionStartTime;
        private HashSet<string> _ignoredProcessesCache;
        private Dictionary<string, string> _iconCache;

        public clsWindowTrackerEngine(
            SessionsRepo sessionsRepo,
            TrackedProcessesRepo processesRepo,
            IgnoredProcessesRepo ignoredRepo)
        {
            _sessionsRepo = sessionsRepo;
            _processesRepo = processesRepo;
            _ignoredRepo = ignoredRepo;

            // تحميل قائمة التجاهل في الذاكرة مرة واحدة لتسريع الفحص
            // -----------------------------------------------------
            LoadIgnoredProcesses();
            _iconCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        // =========================================================================
        // بدء المراقبة
        // =========================================================================
        public void Start()
        {
            if (_hookId != IntPtr.Zero) return;

            // يجب حفظ المندوب في متغير لمنع الـ Garbage Collector من حذفه
            _winEventProc = new clsNativeMethods.WinEventDelegate(WinEventCallback);

            // تركيب الخطاف للاستماع لتغيرات النافذة النشطة من النظام
            _hookId = clsNativeMethods.SetWinEventHook(
                clsNativeMethods.EVENT_SYSTEM_FOREGROUND,
                clsNativeMethods.EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero,
                _winEventProc,
                0, 0,
                clsNativeMethods.WINEVENT_OUTOFCONTEXT);

            // سيتم تفعيل مؤقت الإشعارات فقط عند دخول تطبيق غير منتج
            _notificationTimer = new System.Threading.Timer(CheckNotificationRules, null, System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);

            // تسجيل النافذة النشطة وقت بدء التشغيل مباشرة
            UpdateCurrentProcess(clsNativeMethods.GetForegroundWindow());
        }

        private void CheckNotificationRules(object state)
        {
            if (string.IsNullOrEmpty(_currentProcessName) || _hasNotifiedCurrentSession) return;

            var duration = DateTime.UtcNow - _sessionStartTime;
            _hasNotifiedCurrentSession = true;
            OnNotification?.Invoke("Time Alert! ⚠️", $"You have spent {Math.Round(duration.TotalMinutes)} minutes on {_currentProcessName}.\nConsider taking a break!");
        }

        // =========================================================================
        // إيقاف المراقبة
        // =========================================================================
        public void Stop()
        {
            if (_hookId != IntPtr.Zero)
            {
                _notificationTimer?.Dispose();
                _notificationTimer = null;
                // حفظ بيانات الجلسة المفتوحة حالياً في الداتا بيز قبل إغلاق المراقب
                SaveCurrentSession();
                clsNativeMethods.UnhookWinEvent(_hookId);
                _hookId = IntPtr.Zero;
            }
        }

        // -----------------------------------------------------
        // تحميل قائمة التجاهل للرام
        // -----------------------------------------------------
        private void LoadIgnoredProcesses()
        {
            _ignoredProcessesCache = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var ignored = _ignoredRepo.GetAll();
            foreach (var item in ignored)
            {
                _ignoredProcessesCache.Add(item.ProcessName);
            }
        }

        // -----------------------------------------------------
        // الدالة التي يتم استدعاؤها من النظام عند تغير النافذة
        // -----------------------------------------------------
        private void WinEventCallback(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            UpdateCurrentProcess(hwnd);
        }

        // -----------------------------------------------------
        // دالة مساعدة: جلب عنوان النافذة الحالية
        // -----------------------------------------------------
        private string GetWindowTitle(IntPtr hwnd)
        {
            const int nChars = 1000;
            StringBuilder buff = new StringBuilder(nChars);
            if (clsNativeMethods.GetWindowText(hwnd, buff, nChars) > 0)
            {
                return buff.ToString();
            }
            return string.Empty;
        }

        // =========================================================================
        // تحديث النافذة النشطة حالياً وحفظ الجلسة السابقة
        // =========================================================================
        private void UpdateCurrentProcess(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;

            // 1. جلب معرف العملية من مقبض النافذة (Handle)
            clsNativeMethods.GetWindowThreadProcessId(hwnd, out uint processId);
            if (processId == 0) return;

            string newProcessName;
            string newWindowTitle = GetWindowTitle(hwnd);

            try
            {
                // 2. جلب اسم العملية التشغيلية
                using (var process = Process.GetProcessById((int)processId))
                {
                    newProcessName = process.ProcessName;

                    // استخراج الأيقونة إذا لم تكن موجودة في الذاكرة المؤقتة
                    if (!_iconCache.ContainsKey(newProcessName))
                    {
                        try
                        {
                            string exePath = GetProcessFilename((int)processId);
                            if (!string.IsNullOrEmpty(exePath))
                            {
                                using (var icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath))
                                {
                                    if (icon != null)
                                    {
                                        using (var ms = new System.IO.MemoryStream())
                                        {
                                            icon.ToBitmap().Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                            _iconCache[newProcessName] = Convert.ToBase64String(ms.ToArray());
                                        }
                                    }
                                    else
                                    {
                                        _iconCache[newProcessName] = null;
                                    }
                                }
                            }
                            else
                            {
                                _iconCache[newProcessName] = null;
                            }
                        }
                        catch
                        {
                            _iconCache[newProcessName] = null; // فشل الاستخراج (مثلاً صلاحيات)
                        }
                    }
                }
            }
            catch (Exception)
            {
                // التجاهل في حال كان تطبيق نظام محمي يمنع الوصول لبياناته
                return;
            }

            // 3. التحقق إذا كانت الصفحة لم تتغير (نفس التطبيق ونفس النافذة)
            if (string.Equals(_currentProcessName, newProcessName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(_currentWindowTitle, newWindowTitle, StringComparison.OrdinalIgnoreCase))
            {
                // الخروج فوراً دون فعل أي شيء (لتخفيف العبء)
                return;
            }

            // 4. حفظ بيانات الجلسة السابقة (المنتهية) لأننا انتقلنا لنافذة جديدة
            SaveCurrentSession();

            // 5. بدء الجلسة الجديدة وتسجيل بياناتها في الرام لتتبعها
            _currentProcessName = newProcessName;
            _currentWindowTitle = newWindowTitle;
            _sessionStartTime = DateTime.UtcNow;
            _hasNotifiedCurrentSession = false; // إعادة تعيين حالة الإشعار
            
            // 6. التحقق لمرة واحدة فقط إذا كان التطبيق الجديد غير منتج لتشغيل المؤقت
            CheckAndScheduleNotificationForApp(_currentProcessName);
        }

        private void CheckAndScheduleNotificationForApp(string appName)
        {
            if (string.IsNullOrEmpty(appName) || _ignoredProcessesCache.Contains(appName))
            {
                _notificationTimer?.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
                return;
            }

            // التحقق من قاعدة البيانات لمعرفة ما إذا كان التطبيق غير منتج
            bool isUnproductive = false;
            var apps = new AppsRepo().GetAllWithCategories();
            var app = apps.Find(a => string.Equals(a.AppName, appName, StringComparison.OrdinalIgnoreCase));
            
            if (app != null && !string.IsNullOrEmpty(app.CategoryName))
            {
                var categories = new CategoriesRepo().GetAll();
                var category = categories.Find(c => string.Equals(c.CategoryName, app.CategoryName, StringComparison.OrdinalIgnoreCase));
                
                if (category != null && !category.IsProductive)
                {
                    isUnproductive = true;
                }
            }

            if (isUnproductive)
            {
                // جدولة الإشعار بعد 30 دقيقة
                _notificationTimer?.Change(TimeSpan.FromMinutes(30), System.Threading.Timeout.InfiniteTimeSpan);
            }
            else
            {
                // إيقاف المؤقت إذا كان التطبيق منتج أو غير مصنف
                _notificationTimer?.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
            }
        }

        // =========================================================================
        // حفظ تفاصيل الجلسة لقاعدة البيانات
        // =========================================================================
        private void SaveCurrentSession()
        {
            // لا تحفظ إذا كانت العملية فارغة أو غير مسجلة مسبقاً في الرام
            if (string.IsNullOrEmpty(_currentProcessName)) return;

            // 1. أخذ وقت النهاية الآن، وحساب المدة الكلية للجلسة
            var endTime = DateTime.UtcNow;
            var duration = endTime - _sessionStartTime;

            // 2. فلترة سريعة: تجاهل الجلسات القصيرة جداً (أقل من ثانية) أو البرامج الموجودة بقائمة التجاهل
            if (duration.TotalSeconds < 1 || _ignoredProcessesCache.Contains(_currentProcessName))
            {
                return;
            }

            // 3. إضافة العملية (أو جلب الـ ID الخاص بها) عبر الداتا بيز مع الأيقونة
            _iconCache.TryGetValue(_currentProcessName, out string iconBase64);
            Guid processId = _processesRepo.GetOrAddProcess(_currentProcessName, iconBase64);
            
            // في حال فشل جلب المعرف لسبب ما
            if (processId == Guid.Empty) return;

            // 4. إنشاء كائن الجلسة ببياناته المكتملة
            var session = new Session
            {
                Id = Guid.NewGuid(),
                ProcessId = processId,
                WindowTitle = _currentWindowTitle, // إضافة عنوان النافذة
                StartTimeUTC = _sessionStartTime,
                EndTimeUTC = endTime,
                DurationInSeconds = (int)duration.TotalSeconds,
                IsSynced = false
            };

            // 5. إرسال جميع البيانات للداتا بيز
            _sessionsRepo.Insert(session);

            // 6. Notify UI to refresh
            OnDataUpdated?.Invoke();
        }

        public void Dispose()
        {
            Stop();
        }

        // =========================================================================
        // دالة آمنة لجلب مسار الملف التنفيذي بدون أخطاء Access Denied
        // =========================================================================
        private string GetProcessFilename(int processId)
        {
            IntPtr hProcess = clsNativeMethods.OpenProcess(clsNativeMethods.PROCESS_QUERY_LIMITED_INFORMATION, false, processId);
            if (hProcess != IntPtr.Zero)
            {
                try
                {
                    uint size = 1024;
                    var sb = new System.Text.StringBuilder((int)size);
                    if (clsNativeMethods.QueryFullProcessImageName(hProcess, 0, sb, ref size))
                    {
                        return sb.ToString();
                    }
                }
                finally
                {
                    clsNativeMethods.CloseHandle(hProcess);
                }
            }
            return null;
        }
    }
}