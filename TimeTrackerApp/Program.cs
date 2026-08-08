using System;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    internal static class Program
    {
        static Mutex mutex = new Mutex(true, "{1F6E2A34-6A9D-4C92-A23F-8C7F01306C9A}");

        [STAThread]
        static void Main(string[] args)
        {
            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {
                // التطبيق شغال مسبقاً، لذلك نخرج مباشرة
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. إضافة البرنامج لقائمة بدء التشغيل
            SetStartup();

            // 2. تشغيل محرك التتبع في الخلفية
            var sessionsRepo = new SessionsRepo();
            var processesRepo = new TrackedProcessesRepo();
            var ignoredRepo = new IgnoredProcessesRepo();
            
            using (var tracker = new clsWindowTrackerEngine(sessionsRepo, processesRepo, ignoredRepo))
            {
                tracker.Start();

                var syncService = new TimeTrackerApp.Core.SyncService();
                syncService.StartAutoSync();

                // تطبيق الثيم (Dark Mode أو Light Mode)
                var settingsRepo = new SettingsRepo();
                bool isDark = settingsRepo.GetValue("DarkMode") == "1";
                ThemeManager.ApplyTheme(isDark);

                // 3. تشغيل الواجهة (سواء مخفية أو ظاهرة)
                var mainForm = new MainForm();
                var dummyHandle = mainForm.Handle; // Force window handle creation to allow safe Invoke from background threads
                
                // ربط إشعارات التزامن
                syncService.OnSyncNotification += (title, text) => {
                    mainForm.Invoke((MethodInvoker)delegate {
                        mainForm.ShowNotification(title, text);
                    });
                };

                // توصيل التنبيهات المنبثقة من المراقب للـ Tray Icon
                tracker.OnNotification += (title, text) => {
                    mainForm.Invoke((MethodInvoker)delegate {
                        mainForm.ShowNotification(title, text);
                    });
                };
                
                // إذا تم تمرير /hidden مع التشغيل (من الريجستري)، نخفي النافذة
                if (args.Contains("/hidden"))
                {
                    mainForm.WindowState = FormWindowState.Minimized;
                    mainForm.ShowInTaskbar = false;
                    Application.Run(mainForm);
                }
                else
                {
                    // تأكد من تهيئة WPF
                    if (System.Windows.Application.Current == null)
                    {
                        new System.Windows.Application() { ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown };
                    }
                    else
                    {
                        System.Windows.Application.Current.ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
                    }
                    
                    var splash = new UI.Windows.wndSplash();
                    splash.SplashFinished += (s, e) => {
                        // أغلقت النافذة تلقائياً
                    };
                    splash.ShowDialog();

                    Application.Run(mainForm);
                }
            }

            GC.KeepAlive(mutex);
        }

        private static void SetStartup()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    // نضع مسار التطبيق مع تمرير المعامل /hidden ليعمل في الخلفية
                    key.SetValue("TimeTrackerApp", "\"" + Application.ExecutablePath + "\" /hidden");
                }
            }
            catch (Exception)
            {
                // يمكن إضافة لوج لاحقاً إذا فشل الوصول
                Console.WriteLine("========================\n\n\n\n\n\n\n\n\n\n\n\nErrrrrror in SetStartup \n\n\n\n\n\n\n\n\n=======================");
            }
        }
    }
}
