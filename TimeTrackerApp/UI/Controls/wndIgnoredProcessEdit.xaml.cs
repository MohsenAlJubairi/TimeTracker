using System;
using System.Windows;

namespace TimeTrackerApp
{
    public partial class wndIgnoredProcessEdit : Window
    {
        public string ProcessName { get; private set; }

        public wndIgnoredProcessEdit()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a process name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ProcessName = txtName.Text.Trim();

            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
