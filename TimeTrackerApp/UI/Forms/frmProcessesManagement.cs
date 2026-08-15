using System;
using System.Windows.Forms;

namespace TimeTrackerApp
{
    public partial class frmProcessesManagement : Form
    {
        public frmProcessesManagement()
        {
            InitializeComponent();
            
            // إعداد الوضع الليلي
            ApplyTheme(ThemeManager.IsDarkMode);
            ctrlTrackedProcessesList1.LinkTheme();
            ctrlIgnoredProcessesList1.LinkTheme();
            
            ThemeManager.ThemeChanged += ApplyTheme;
            this.FormClosed += (s, e) => ThemeManager.ThemeChanged -= ApplyTheme;
        }

        private void ApplyTheme(bool isDark)
        {
            this.BackColor = isDark ? System.Drawing.Color.Black : System.Drawing.Color.FromArgb(250, 250, 252);
        }

        private void frmProcessesManagement_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(RefreshData));
                return;
            }
            ctrlTrackedProcessesList1.LoadApps();
            ctrlIgnoredProcessesList1.LoadData();
        }
    }
}
