using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using TimeTracker.Core.Models;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    public partial class ctrlTrackedProcessesList : UserControl
    {
        public static readonly DependencyProperty TrackedProcessesProperty =
            DependencyProperty.Register("TrackedProcesses", typeof(ObservableCollection<TrackedProcess>), typeof(ctrlTrackedProcessesList),
                new PropertyMetadata(null));

        public ObservableCollection<TrackedProcess> TrackedProcesses
        {
            get { return (ObservableCollection<TrackedProcess>)GetValue(TrackedProcessesProperty); }
            set { SetValue(TrackedProcessesProperty, value); }
        }

        private TrackedProcessesRepo _processRepo;
        private AppsRepo _appsRepo;
        private IgnoredProcessesRepo _ignoredRepo;
        public static Action RefreshRequested;

        public ctrlTrackedProcessesList()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) return;

            this.LinkTheme();
            TrackedProcesses = new ObservableCollection<TrackedProcess>();
            _processRepo = new TrackedProcessesRepo();
            _appsRepo = new AppsRepo();
            _ignoredRepo = new IgnoredProcessesRepo();
            
            RefreshRequested = () => 
            {
                if (cmbApps.SelectedValue is Guid appId)
                {
                    LoadProcessesForApp(appId);
                }
            };

            LoadApps();
        }

        private void LoadApps()
        {
            var apps = _appsRepo.GetAllWithCategories();
            cmbApps.ItemsSource = apps;
            if (apps.Count > 0)
            {
                cmbApps.SelectedIndex = 0;
            }
        }

        private void cmbApps_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbApps.SelectedValue is Guid appId)
            {
                LoadProcessesForApp(appId);
            }
        }

        private void LoadProcessesForApp(Guid appId)
        {
            TrackedProcesses.Clear();
            var processes = _processRepo.GetAllByAppId(appId);
            foreach (var p in processes)
            {
                TrackedProcesses.Add(p);
            }
        }

        private void btnIgnoreProcess_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is TrackedProcess item)
            {
                var result = MessageBox.Show($"Are you sure you want to ignore '{item.ProcessName}'?\nThis will stop tracking it in the future.", "Confirm Ignore", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    var newIgnored = new IgnoredProcess { ProcessName = item.ProcessName };
                    if (_ignoredRepo.Insert(newIgnored))
                    {
                        TrackedProcesses.Remove(item);
                        ctrlIgnoredProcessesList.RefreshRequested?.Invoke();
                        MessageBox.Show($"'{item.ProcessName}' has been added to the Ignored List.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }
    }
}
