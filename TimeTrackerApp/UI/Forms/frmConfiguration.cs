using System;
using System.Windows.Forms;

namespace TimeTrackerApp
{
    public partial class frmConfiguration : Form
    {
        public frmConfiguration()
        {
            InitializeComponent();
            
            // إعداد الوضع الليلي
            ApplyTheme(ThemeManager.IsDarkMode);
            ThemeManager.ThemeChanged += ApplyTheme;
            this.FormClosed += (s, e) => ThemeManager.ThemeChanged -= ApplyTheme;
        }

        private void ApplyTheme(bool isDark)
        {
            this.BackColor = isDark ? System.Drawing.Color.Black : System.Drawing.Color.FromArgb(250, 250, 252);
        }

        private void frmConfiguration_Load(object sender, EventArgs e)
        {
            // The WPF control handles its own loading
        }
    }
}
