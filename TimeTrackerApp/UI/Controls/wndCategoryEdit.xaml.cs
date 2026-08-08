using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace TimeTrackerApp
{
    public partial class wndCategoryEdit : Window
    {
        public string CategoryName { get; private set; }
        public string HexColor { get; private set; }
        public bool IsProductive { get; private set; }

        private List<ColorItem> _colors;

        public wndCategoryEdit(string initialName = "", string initialColor = "#FF3366", bool initialProductive = true)
        {
            InitializeComponent();
            
            txtTitle.Text = string.IsNullOrEmpty(initialName) ? "New Category" : "Edit Category";
            txtName.Text = initialName;
            chkProductive.IsChecked = initialProductive;

            // Load predefined colors
            _colors = new List<ColorItem>
            {
                new ColorItem("#FF3B30"), // Red
                new ColorItem("#FF9500"), // Orange
                new ColorItem("#FFCC00"), // Yellow
                new ColorItem("#34C759"), // Green
                new ColorItem("#5AC8FA"), // Light Blue
                new ColorItem("#007AFF"), // Blue
                new ColorItem("#5856D6"), // Purple
                new ColorItem("#FF2D55"), // Pink
                new ColorItem("#8E8E93"), // Gray
                new ColorItem("#2C3E50"), // Dark Slate
                new ColorItem("#1ABC9C"), // Teal
                new ColorItem("#E67E22")  // Carrot
            };

            // Set initial selected color
            var selected = _colors.FirstOrDefault(c => c.Hex.Equals(initialColor, StringComparison.OrdinalIgnoreCase));
            if (selected != null) selected.IsSelected = true;
            else if (_colors.Count > 0) _colors[0].IsSelected = true;

            icColors.ItemsSource = _colors;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a category name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedColor = _colors.FirstOrDefault(c => c.IsSelected) ?? _colors[0];

            CategoryName = txtName.Text.Trim();
            HexColor = selectedColor.Hex;
            IsProductive = chkProductive.IsChecked ?? false;

            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }

    public class ColorItem : System.ComponentModel.INotifyPropertyChanged
    {
        public string Hex { get; }
        public Brush Brush { get; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(IsSelected)));
                }
            }
        }

        public ColorItem(string hex)
        {
            Hex = hex;
            Brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    }
}
