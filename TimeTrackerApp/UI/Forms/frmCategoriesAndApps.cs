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
            // سيتم ربط البيانات الحقيقية من قاعدة البيانات هنا في المرحلة القادمة
        }
    }
}
