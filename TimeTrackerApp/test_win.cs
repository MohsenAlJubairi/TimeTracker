using System;
using System.Threading;
using System.Windows;
using TimeTrackerApp.UI.Windows;

namespace TestApp
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            var app = new Application();
            var win = new wndSplash();
            win.SplashFinished += (s, e) => { win.Close(); app.Shutdown(); };
            app.Run(win);
        }
    }
}
