using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace TimeTrackerApp.UI.Forms
{
    public partial class frmSplash : Form
    {
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;

        public frmSplash()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            webView.Dock = DockStyle.Fill;
            this.Controls.Add(webView);
            
            var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Path.GetTempPath(), "TimeTrackerWebView"));
            await webView.EnsureCoreWebView2Async(env);
            
            string htmlPath = Path.Combine(Application.StartupPath, "UI", "Assets", "splash.html");
            webView.Source = new Uri(htmlPath);
        }
    }
}
