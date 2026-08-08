using System;
using System.Windows;

namespace TimeTrackerApp
{
    public static class ThemeManager
    {
        public static event Action<bool> ThemeChanged;
        public static bool IsDarkMode { get; private set; }

        public static void ApplyTheme(bool isDark)
        {
            if (Application.Current == null)
            {
                // إذا لم يكن التطبيق قد أنشأ كائن Application، ننشئه (عادة بيئة WinForms)
                new Application() { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            }

            var app = Application.Current;
            app.Resources.MergedDictionaries.Clear();

            string themeUri = isDark 
                ? "pack://application:,,,/TimeTrackerApp;component/UI/Themes/DarkTheme.xaml"
                : "pack://application:,,,/TimeTrackerApp;component/UI/Themes/LightTheme.xaml";

            var dict = new ResourceDictionary { Source = new Uri(themeUri, UriKind.Absolute) };
            app.Resources.MergedDictionaries.Add(dict);

            IsDarkMode = isDark;
            ThemeChanged?.Invoke(isDark);
        }

        public static void LinkTheme(this FrameworkElement element)
        {
            // تطبيق الثيم الحالي
            UpdateElementTheme(element, IsDarkMode);
            
            // الاشتراك في التغييرات المستقبلية
            ThemeChanged += (isDark) => {
                UpdateElementTheme(element, isDark);
            };
        }

        private static void UpdateElementTheme(FrameworkElement element, bool isDark)
        {
            element.Dispatcher.Invoke(() => {
                element.Resources.MergedDictionaries.Clear();
                string themeUri = isDark 
                    ? "pack://application:,,,/TimeTrackerApp;component/UI/Themes/DarkTheme.xaml"
                    : "pack://application:,,,/TimeTrackerApp;component/UI/Themes/LightTheme.xaml";

                var dict = new ResourceDictionary { Source = new Uri(themeUri, UriKind.Absolute) };
                element.Resources.MergedDictionaries.Add(dict);
            });
        }
    }
}
