using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TimeTracker.Core.Models;
using TimeTrackerApp.Data.Repositories;

namespace TimeTrackerApp
{
    public partial class ctrlCategoriesList : UserControl
    {
        public static readonly DependencyProperty CategoriesProperty =
            DependencyProperty.Register("Categories", typeof(ObservableCollection<CategoryItemView>), typeof(ctrlCategoriesList),
                new PropertyMetadata(null));

        public ObservableCollection<CategoryItemView> Categories
        {
            get { return (ObservableCollection<CategoryItemView>)GetValue(CategoriesProperty); }
            set { SetValue(CategoriesProperty, value); }
        }

        private CategoriesRepo _repo;

        public ctrlCategoriesList()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) return;

            this.LinkTheme();
            Categories = new ObservableCollection<CategoryItemView>();
            _repo = new CategoriesRepo();
            
            LoadData();
        }

        private void LoadData()
        {
            Categories.Clear();
            var dbCategories = _repo.GetAll();
            foreach (var c in dbCategories)
            {
                Categories.Add(new CategoryItemView
                {
                    Id = c.Id,
                    CategoryName = c.CategoryName,
                    HexColor = string.IsNullOrEmpty(c.HexColor) ? "#8E8E93" : c.HexColor,
                    IsProductive = c.IsProductive
                });
            }
        }

        private void btnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new wndCategoryEdit();
            if (wnd.ShowDialog() == true)
            {
                var newCategory = new Category
                {
                    Id = Guid.NewGuid(),
                    CategoryName = wnd.CategoryName,
                    HexColor = wnd.HexColor,
                    IsProductive = wnd.IsProductive
                };
                
                if (_repo.Insert(newCategory))
                {
                    LoadData();
                }
            }
        }

        private void btnEditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is CategoryItemView item)
            {
                var wnd = new wndCategoryEdit(item.CategoryName, item.HexColor, item.IsProductive);
                if (wnd.ShowDialog() == true)
                {
                    var updatedCategory = new Category
                    {
                        Id = item.Id,
                        CategoryName = wnd.CategoryName,
                        HexColor = wnd.HexColor,
                        IsProductive = wnd.IsProductive
                    };

                    if (_repo.Update(updatedCategory))
                    {
                        LoadData();
                    }
                }
            }
        }
    }

    public class CategoryItemView
    {
        public Guid Id { get; set; }
        public string CategoryName { get; set; }
        public string HexColor { get; set; }
        public bool IsProductive { get; set; }

        public string ProductivityText => IsProductive ? "Productive" : "Neutral";
        public string ProductivityBgColor => IsProductive 
            ? (ThemeManager.IsDarkMode ? "#1B4D22" : "#E5F4EB") 
            : (ThemeManager.IsDarkMode ? "#2D2D2D" : "#F5F5F5");
        public string ProductivityTextColor => IsProductive 
            ? (ThemeManager.IsDarkMode ? "#81C784" : "#28A745") 
            : (ThemeManager.IsDarkMode ? "#A0A0A5" : "#6C757D");
    }
}
