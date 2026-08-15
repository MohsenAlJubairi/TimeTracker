using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using TimeTrackerApp.Data.Repositories;
using TimeTracker.Core.Models;
using System.Threading;

namespace TimeTrackerApp.Core
{
    public class SyncService
    {
        private static readonly HttpClient client = new HttpClient();
        // قم بتعديل هذا الرابط ليتوافق مع رابط الـ API السحابي بعد الرفع (حالياً يستخدم بورت الاختبار المحلي 7187)
        private const string API_BASE_URL = "http://mohsennabil.runasp.net/api/sync/"; 
        
        private AppsRepo appsRepo = new AppsRepo();
        private CategoriesRepo categoriesRepo = new CategoriesRepo();
        private IgnoredProcessesRepo ignoredRepo = new IgnoredProcessesRepo();
        private SessionsRepo sessionsRepo = new SessionsRepo();
        private TrackedProcessesRepo processesRepo = new TrackedProcessesRepo();
        
        // أحداث (Events) لإرسال الإشعارات للواجهة
        public event Action<string, string> OnSyncNotification;

        private Timer _syncTimer;

        public void StartAutoSync()
        {
            // تشغيل التزامن كل 5 دقائق
            _syncTimer = new Timer(async (e) => await PerformSyncAsync(), null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
        }

        public void StopAutoSync()
        {
            _syncTimer?.Dispose();
        }

        public async Task<bool> PerformSyncAsync()
        {
            try
            {
                var payload = new
                {
                    Categories = categoriesRepo.GetUnsynced().Select(c => new {
                        c.Id, 
                        CategoryName = c.CategoryName ?? "", 
                        HexColor = c.HexColor ?? "", 
                        c.IsProductive, 
                        c.IsSynced, 
                        UpdatedAtUTC = c.UpdatedAtUTC.ToString("O")
                    }),
                    Apps = appsRepo.GetUnsynced().Select(a => new {
                        a.Id, 
                        DisplayName = a.DisplayName ?? "", 
                        a.CategoryId, 
                        IconBase64 = a.IconBase64 ?? "", 
                        a.IsSynced,
                        UpdatedAtUTC = a.UpdatedAtUTC.ToString("O")
                    }),
                    Processes = processesRepo.GetUnsynced().Select(p => new {
                        p.Id, 
                        ProcessName = p.ProcessName ?? "", 
                        p.AppId, 
                        p.IsSynced,
                        UpdatedAtUTC = p.UpdatedAtUTC.ToString("O")
                    }),
                    Sessions = sessionsRepo.GetUnsyncedSessions().Select(s => new {
                        s.Id, 
                        s.ProcessId, 
                        WindowTitle = s.WindowTitle ?? "", 
                        s.DurationInSeconds, 
                        s.IsSynced,
                        StartTimeUTC = s.StartTimeUTC.ToString("O"),
                        EndTimeUTC = s.EndTimeUTC.ToString("O")
                    }),
                    IgnoredProcesses = ignoredRepo.GetUnsynced()
                };

                // التحقق مما إذا كان هناك بيانات للتزامن أساساً
                if (!payload.Categories.Any() && !payload.Apps.Any() && 
                    !payload.Processes.Any() && !payload.Sessions.Any() && !payload.IgnoredProcesses.Any())
                {
                    return true; // لا يوجد شيء لرفعه
                }

                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(API_BASE_URL + "push", content);
                
                if (response.IsSuccessStatusCode)
                {
                    // تحديث الحالة محلياً إلى متزامن
                    if (payload.Categories.Any()) categoriesRepo.MarkAsSynced(string.Join(",", payload.Categories.Select(c => c.Id)));
                    if (payload.Apps.Any()) appsRepo.MarkAsSynced(string.Join(",", payload.Apps.Select(a => a.Id)));
                    if (payload.Processes.Any()) processesRepo.MarkAsSynced(string.Join(",", payload.Processes.Select(p => p.Id)));
                    if (payload.Sessions.Any()) sessionsRepo.MarkAsSynced(string.Join(",", payload.Sessions.Select(s => s.Id)));
                    if (payload.IgnoredProcesses.Any()) ignoredRepo.MarkAsSynced(string.Join(",", payload.IgnoredProcesses.Select(i => i.ProcessName)));

                    OnSyncNotification?.Invoke("نجاح التزامن", "تم رفع البيانات الجديدة إلى السحابة بنجاح!");
                    return true;
                }
                
                // في حال فشل الاستجابة من السيرفر
                var errorResponse = await response.Content.ReadAsStringAsync();
                
                string detailedErrors = "";
                try {
                    // محاولة استخراج الأخطاء المحددة
                    dynamic errorObj = serializer.Deserialize<dynamic>(errorResponse);
                    if (errorObj != null && errorObj.ContainsKey("errors")) {
                        var errs = (System.Collections.Generic.IDictionary<string, object>)errorObj["errors"];
                        foreach(var kv in errs) {
                            var messages = (System.Collections.ArrayList)kv.Value;
                            detailedErrors += $"{kv.Key}: {messages[0]}\n";
                        }
                    }
                } catch { }

                string msg = string.IsNullOrEmpty(detailedErrors) ? errorResponse : detailedErrors;
                OnSyncNotification?.Invoke("فشل التزامن", $"تفاصيل الخطأ:\n{msg}");
                
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sync Error: " + ex.Message);
                OnSyncNotification?.Invoke("خطأ في الاتصال", "تعذر الاتصال بالسحابة: " + ex.Message);
                return false;
            }
        }
    }
}
