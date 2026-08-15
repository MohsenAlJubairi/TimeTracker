using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace TimeTrackerApp
{
    public partial class frmCategoriesAndApps : Form
    {
        public frmCategoriesAndApps()
        {
            InitializeComponent();
            
            // إعداد الوضع الليلي
            ApplyTheme(ThemeManager.IsDarkMode);
            ctrlCategoriesList1.LinkTheme();
            ctrlAppsList1.LinkTheme();
            
            ThemeManager.ThemeChanged += ApplyTheme;
            this.FormClosed += (s, e) => ThemeManager.ThemeChanged -= ApplyTheme;
        }

        private void ApplyTheme(bool isDark)
        {
            this.BackColor = isDark ? Color.Black : ColorTranslator.FromHtml("#F5F5F7");
        }

        private void frmCategoriesAndApps_Load(object sender, EventArgs e)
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
            ctrlCategoriesList1.LoadData();
            ctrlAppsList1.LoadData();
        }
    }
}
