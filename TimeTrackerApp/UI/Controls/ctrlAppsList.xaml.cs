using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    public partial class ctrlAppsList : UserControl
    {
        public static readonly DependencyProperty AppsProperty =
            DependencyProperty.Register("Apps", typeof(ObservableCollection<AppItemView>), typeof(ctrlAppsList),
                new PropertyMetadata(null));

        public ObservableCollection<AppItemView> Apps
        {
            get { return (ObservableCollection<AppItemView>)GetValue(AppsProperty); }
            set { SetValue(AppsProperty, value); }
        }

        private AppsRepo _appsRepo;
        private CategoriesRepo _categoriesRepo;
        private List<AppItemView> _allApps;

        public ctrlAppsList()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) return;
            
            this.LinkTheme();
            Apps = new ObservableCollection<AppItemView>();
            _allApps = new List<AppItemView>();
            _appsRepo = new AppsRepo();
            _categoriesRepo = new CategoriesRepo();
            
            LoadData();
        }

        private void LoadData()
        {
            _allApps.Clear();
            var dbApps = _appsRepo.GetAllWithCategories();
            foreach (var a in dbApps)
            {
                _allApps.Add(new AppItemView
                {
                    AppId = a.AppId,
                    AppName = a.AppName,
                    CategoryId = a.CategoryId,
                    CategoryName = string.IsNullOrEmpty(a.CategoryName) ? "Uncategorized" : a.CategoryName,
                    CategoryHexColor = string.IsNullOrEmpty(a.HexColor) ? "#8E8E93" : a.HexColor,
                    IconBase64 = a.IconBase64
                });
            }

            FilterList(txtSearch?.Text ?? string.Empty);
        }

        private void FilterList(string query)
        {
            Apps.Clear();
            var filtered = _allApps.Where(a => string.IsNullOrWhiteSpace(query) || a.AppName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            foreach (var a in filtered)
            {
                Apps.Add(a);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch != null)
            {
                FilterList(txtSearch.Text);
            }
        }

        private void btnEditApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is AppItemView item)
            {
                var categories = _categoriesRepo.GetAll();
                var wnd = new wndAppCategorySelect(item.AppName, categories, item.CategoryId);
                if (wnd.ShowDialog() == true)
                {
                    if (_appsRepo.UpdateCategory(item.AppId, wnd.SelectedCategoryId))
                    {
                        LoadData();
                    }
                }
            }
        }
    }

    public class AppItemView
    {
        public Guid AppId { get; set; }
        public string AppName { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryHexColor { get; set; }
        public string IconBase64 { get; set; }

        public System.Windows.Media.ImageSource AppIconImage 
        {
            get
            {
                if (string.IsNullOrEmpty(IconBase64)) return null;
                try
                {
                    byte[] imageBytes = Convert.FromBase64String(IconBase64);
                    using (var ms = new System.IO.MemoryStream(imageBytes))
                    {
                        var image = new System.Windows.Media.Imaging.BitmapImage();
                        image.BeginInit();
                        image.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        image.StreamSource = ms;
                        image.EndInit();
                        return image;
                    }
                }
                catch { return null; }
            }
        }
    }
}
