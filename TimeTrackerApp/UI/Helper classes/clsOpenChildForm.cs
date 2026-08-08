using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTrackerApp
{
    static public class clsOpenChiledForm
    {
        public static Form activeForm;
        private static Dictionary<Type, Form> _formCache = new Dictionary<Type, Form>();

        public static void OpenChlidForm(Form childForm, Control panelContainer, FormWindowState hostedState = FormWindowState.Normal)
        {
            if (activeForm != null && activeForm.GetType() != childForm.GetType())
            {
                activeForm.Hide();
            }

            Type formType = childForm.GetType();
            Form formToShow;

            if (_formCache.ContainsKey(formType) && !_formCache[formType].IsDisposed)
            {
                formToShow = _formCache[formType];
                // we don't need the passed childForm instance if we found one in cache
                if (childForm != formToShow)
                {
                    childForm.Dispose();
                }
            }
            else
            {
                formToShow = childForm;
                formToShow.TopLevel = false;
                formToShow.FormBorderStyle = FormBorderStyle.None;
                formToShow.Dock = DockStyle.Fill;
                panelContainer.Controls.Add(formToShow);
                
                _formCache[formType] = formToShow;
            }

            activeForm = formToShow;
            panelContainer.Tag = formToShow;
            formToShow.WindowState = hostedState;
            formToShow.BringToFront();
            formToShow.Show();

            // Refresh data if it's the dashboard
            if (formToShow is frmDashboard dashboard)
            {
                dashboard.RefreshData();
            }
        }
    }
}
