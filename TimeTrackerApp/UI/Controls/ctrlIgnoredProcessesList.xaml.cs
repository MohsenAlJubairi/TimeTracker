using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using TimeTracker.Core.Models;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    public partial class ctrlIgnoredProcessesList : UserControl
    {
        public static readonly DependencyProperty IgnoredProcessesProperty =
            DependencyProperty.Register("IgnoredProcesses", typeof(ObservableCollection<IgnoredProcess>), typeof(ctrlIgnoredProcessesList),
                new PropertyMetadata(null));

        public ObservableCollection<IgnoredProcess> IgnoredProcesses
        {
            get { return (ObservableCollection<IgnoredProcess>)GetValue(IgnoredProcessesProperty); }
            set { SetValue(IgnoredProcessesProperty, value); }
        }

        private IgnoredProcessesRepo _repo;
        public static Action RefreshRequested;

        public ctrlIgnoredProcessesList()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) return;

            this.LinkTheme();
            IgnoredProcesses = new ObservableCollection<IgnoredProcess>();
            _repo = new IgnoredProcessesRepo();
            
            RefreshRequested = LoadData;
            LoadData();
        }

        private void LoadData()
        {
            IgnoredProcesses.Clear();
            var dbProcesses = _repo.GetAll();
            foreach (var p in dbProcesses)
            {
                IgnoredProcesses.Add(p);
            }
        }

        private void btnAddIgnoredProcess_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new wndIgnoredProcessEdit();
            if (wnd.ShowDialog() == true)
            {
                var newProcess = new IgnoredProcess
                {
                    ProcessName = wnd.ProcessName
                };
                
                if (_repo.Insert(newProcess))
                {
                    LoadData();
                }
            }
        }

        private void btnDeleteIgnoredProcess_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is IgnoredProcess item)
            {
                var result = MessageBox.Show($"Are you sure you want to remove '{item.ProcessName}' from the blocked list?", "Confirm Remove", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    if (_repo.Delete(item.ProcessName))
                    {
                        LoadData();
                        ctrlTrackedProcessesList.RefreshRequested?.Invoke();
                    }
                }
            }
        }
    }
}
