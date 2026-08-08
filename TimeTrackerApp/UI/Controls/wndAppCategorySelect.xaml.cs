using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using TimeTracker.Core.Models;

namespace TimeTrackerApp
{
    public partial class wndAppCategorySelect : Window
    {
        public Guid? SelectedCategoryId { get; private set; }

        public wndAppCategorySelect(string appName, List<Category> categories, Guid? currentCategoryId)
        {
            InitializeComponent();
            
            txtTitle.Text = $"Assign Category: {appName}";

            var items = new List<CategorySelectionItem>();
            
            // Add a "None" option
            items.Add(new CategorySelectionItem 
            { 
                Id = null, 
                CategoryName = "None", 
                HexColorBrush = new SolidColorBrush(Colors.Gray) 
            });

            foreach (var c in categories)
            {
                var hex = string.IsNullOrEmpty(c.HexColor) ? "#8E8E93" : c.HexColor;
                items.Add(new CategorySelectionItem
                {
                    Id = c.Id,
                    CategoryName = c.CategoryName,
                    HexColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex))
                });
            }

            cmbCategories.ItemsSource = items;

            // Set initially selected category
            if (currentCategoryId.HasValue)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].Id == currentCategoryId.Value)
                    {
                        cmbCategories.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                cmbCategories.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCategories.SelectedItem is CategorySelectionItem selected)
            {
                SelectedCategoryId = selected.Id;
            }
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }

    public class CategorySelectionItem
    {
        public Guid? Id { get; set; }
        public string CategoryName { get; set; }
        public SolidColorBrush HexColorBrush { get; set; }
    }
}
