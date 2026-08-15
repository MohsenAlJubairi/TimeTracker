using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    public partial class ctrlConfiguration : UserControl
    {
        private SettingsRepo _repo;
        private bool _isLoaded = false;
        private const string AppName = "MyTimeTrackerApp";

        public ctrlConfiguration()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) return;

            this.LinkTheme();
            _repo = new SettingsRepo();
            LoadSettings();
        }

        private void LoadSettings()
        {
            try
            {
                // 1. Load Start with Windows (from Registry)
                chkRunOnStartup.IsChecked = IsStartupEnabled();

                // 2. Load Idle Timeout (from DB)
                var idleStr = _repo.GetValue("IdleTimeoutMinutes");
                //txtIdleTimeout.Text = string.IsNullOrEmpty(idleStr) ? "5" : idleStr;

                // 3. Load Auto Sync (from DB)
                var autoSyncStr = _repo.GetValue("AutoSync");
                chkAutoSync.IsChecked = autoSyncStr == "1";

                // 4. Load Sync Frequency (from DB)
                var freqStr = _repo.GetValue("SyncInterval");
                if (string.IsNullOrEmpty(freqStr)) freqStr = "15"; // default
                
                foreach (ComboBoxItem item in cmbSyncFrequency.Items)
                {
                    if (item.Tag.ToString() == freqStr)
                    {
                        cmbSyncFrequency.SelectedItem = item;
                        break;
                    }
                }

                // 5. Load Cloud Database URL (from DB)
                txtCloudUrl.Text = _repo.GetValue("CloudDatabaseUrl") ?? "";

                // 6. Load Dark Mode
                chkDarkMode.IsChecked = _repo.GetValue("DarkMode") == "1";
            }
            finally
            {
                _isLoaded = true;
            }
        }

        private void Setting_Changed(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded) return;

            if (sender == chkRunOnStartup)
            {
                SetStartup(chkRunOnStartup.IsChecked == true);
                _repo.SetValue("RunOnStartup", (chkRunOnStartup.IsChecked == true) ? "1" : "0");
            }
            else if (sender == chkAutoSync)
            {
                _repo.SetValue("AutoSync", (chkAutoSync.IsChecked == true) ? "1" : "0");
            }
            else if (sender == chkDarkMode)
            {
                bool isDark = chkDarkMode.IsChecked == true;
                _repo.SetValue("DarkMode", isDark ? "1" : "0");
                ThemeManager.ApplyTheme(isDark);
            }
        }

        private void TextBoxSetting_Changed(object sender, TextChangedEventArgs e)
        {
            if (!_isLoaded) return;

            //if (sender == txtIdleTimeout)
            //{
            //    if (int.TryParse(txtIdleTimeout.Text, out int minutes) && minutes > 0)
            //    {
            //        _repo.SetValue("IdleTimeoutMinutes", minutes.ToString());
            //    }
            //}
            else if (sender == txtCloudUrl)
            {
                _repo.SetValue("CloudDatabaseUrl", txtCloudUrl.Text.Trim());
            }
        }

        private void ComboBoxSetting_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded) return;

            if (sender == cmbSyncFrequency && cmbSyncFrequency.SelectedItem is ComboBoxItem item)
            {
                _repo.SetValue("SyncInterval", item.Tag.ToString());
            }
        }

        // ==========================================
        // Registry Logic for Windows Startup
        // ==========================================
        private bool IsStartupEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key != null)
                    {
                        return key.GetValue(AppName) != null;
                    }
                }
            }
            catch (Exception)
            {
                // Fallback on DB if Registry access fails
                return _repo.GetValue("RunOnStartup") == "1";
            }
            return false;
        }

        private void SetStartup(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null)
                    {
                        if (enable)
                        {
                            // Point to the executable path
                            string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                            // Ensure the path is properly quoted
                            key.SetValue(AppName, $"\"{exePath}\"");
                        }
                        else
                        {
                            key.DeleteValue(AppName, false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to change startup settings. You may need to run the application as administrator.\n\nError: {ex.Message}", "Registry Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
