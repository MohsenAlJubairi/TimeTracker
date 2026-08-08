using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace TimeTrackerApp.UI.Windows
{
    public partial class wndSplash : Window
    {
        public event EventHandler SplashFinished;
        private DispatcherTimer timer;

        public wndSplash()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var env = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, Path.GetTempPath());
                await webView.EnsureCoreWebView2Async(env);
                
                string assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UI", "Assets");
                webView.CoreWebView2.SetVirtualHostNameToFolderMapping("assets.local", assetsPath, Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
                
                webView.Source = new Uri("http://assets.local/splash.html");
            }
            catch (Exception ex)
            {
                // إذا لم يكن متصفح WebView2 مثبتاً أو فشل التهيئة، يظهر النص البديل ولا يتعطل النظام
                Console.WriteLine("WebView2 Error: " + ex.Message);
                webView.Visibility = Visibility.Collapsed;
                fallbackText.Visibility = Visibility.Visible;
            }

            StartTimer();
        }

        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5);
            timer.Tick += (s, ev) =>
            {
                timer.Stop();
                SplashFinished?.Invoke(this, EventArgs.Empty);
                this.Close();
            };
            timer.Start();
        }
    }
}
