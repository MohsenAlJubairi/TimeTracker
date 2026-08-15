using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using TimeTrackerApp.Data.Repositories;
using System.Windows.Forms;

namespace TimeTrackerApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            btnDashBoard_Click(new object(), new EventArgs());

            // إعداد System Tray
            SetupSystemTray();
            this.FormClosing += MainForm_FormClosing;
            
            // إصلاح مشكلة الأيقونة: استخراج الأيقونة المدمجة في الـ exe وتعيينها للنافذة والـ System Tray
            try {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (notifyIcon1 != null) notifyIcon1.Icon = this.Icon;
            } catch { }

            // إعداد الوضع الليلي
            ApplyTheme(ThemeManager.IsDarkMode);
            ThemeManager.ThemeChanged += ApplyTheme;

            // الاشتراك بتحديثات البيانات من المحرك
            clsWindowTrackerEngine.OnDataUpdated += Tracker_OnDataUpdated;
        }

        private void Tracker_OnDataUpdated()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(Tracker_OnDataUpdated));
                return;
            }

            if (clsOpenChiledForm.activeForm is frmDashboard dashboard)
            {
                dashboard.RefreshData();
            }
            else if (clsOpenChiledForm.activeForm is frmCategoriesAndApps frmCats)
            {
                frmCats.RefreshData();
            }
            else if (clsOpenChiledForm.activeForm is frmProcessesManagement frmProcs)
            {
                frmProcs.RefreshData();
            }
        }

        private void ApplyTheme(bool isDark)
        {
            this.BackColor = isDark ? System.Drawing.Color.Black : System.Drawing.Color.FromArgb(250, 250, 252);
            panCenter.BackColor = this.BackColor;
            lbTitle.ForeColor = isDark ? System.Drawing.Color.White : System.Drawing.Color.Black;
           // panNav.BackColor = isDark ? System.Drawing.Color.FromArgb(18, 18, 18) : System.Drawing.Color.White;
        }

        private bool _isForceClose = false;

        private void SetupSystemTray()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("Open Dashboard", null, (s, e) => { ShowApp(); btnDashBoard_Click(null, EventArgs.Empty); });
            menu.Items.Add("Settings", null, (s, e) => { ShowApp(); btnConfiguration_Click(null, EventArgs.Empty); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit", null, (s, e) => { _isForceClose = true; Application.Exit(); });

            notifyIcon1.ContextMenuStrip = menu;
            notifyIcon1.DoubleClick += (s, e) => ShowApp();
        }

        public void ShowApp()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            this.BringToFront();
        }

        public void HideApp()
        {
            this.Hide();
            this.ShowInTaskbar = false;
            notifyIcon1.ShowBalloonTip(3000, "Time Tracker", "Time Tracker is running in the background", ToolTipIcon.Info);
        }

        public void ShowNotification(string title, string text)
        {
            notifyIcon1.ShowBalloonTip(5000, title, text, ToolTipIcon.Warning);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Allow the form to close naturally. 
            // Hide the tray icon so it doesn't leave a ghost icon behind.
            if (notifyIcon1 != null)
            {
                notifyIcon1.Visible = false;
                notifyIcon1.Dispose();
            }
        }

        protected override void SetVisibleCore(bool value)
        {
            // إذا كان التشغيل في وضع المخفي (من بدء التشغيل)، نمنع النافذة من الظهور تماماً
            if (!this.IsHandleCreated && Environment.GetCommandLineArgs().Contains("/hidden"))
            {
                value = false;
                CreateHandle();
            }
            base.SetVisibleCore(value);
        }


        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            lbTitle.Text = "Dashboard";
            clsOpenChiledForm.OpenChlidForm(new frmDashboard(), this.panCenter);
        }

        private void btnAppsAndCategories_Click(object sender, EventArgs e)
        {
            lbTitle.Text = "Categories And Apps";
            clsOpenChiledForm.OpenChlidForm(new frmCategoriesAndApps(), this.panCenter);
        }

        private void btnIgnoredProcess_Click(object sender, EventArgs e)
        {
            lbTitle.Text = "Ignored Process";
            clsOpenChiledForm.OpenChlidForm(new frmProcessesManagement(), this.panCenter);
        }

        private void btnConfiguration_Click(object sender, EventArgs e)
        {
            lbTitle.Text = "Configuration";
            clsOpenChiledForm.OpenChlidForm(new frmConfiguration(), this.panCenter);
        }
    }
}
