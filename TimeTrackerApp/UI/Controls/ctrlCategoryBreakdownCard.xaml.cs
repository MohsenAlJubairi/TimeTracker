using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TimeTrackerApp
{
    public partial class ctrlCategoryBreakdownCard : UserControl
    {
        public static readonly DependencyProperty CategoriesProperty =
            DependencyProperty.Register("Categories", typeof(ObservableCollection<CategoryBreakdownItem>), typeof(ctrlCategoryBreakdownCard),
                new PropertyMetadata(null));

        public ObservableCollection<CategoryBreakdownItem> Categories
        {
            get { return (ObservableCollection<CategoryBreakdownItem>)GetValue(CategoriesProperty); }
            set { SetValue(CategoriesProperty, value); }
        }

        public ctrlCategoryBreakdownCard()
        {
            InitializeComponent();
            this.LinkTheme();
            Categories = new ObservableCollection<CategoryBreakdownItem>();
        }
    }

    public class CategoryBreakdownItem
    {
        public string CategoryName { get; set; }
        public string PercentageText { get; set; }
        public Brush HexColor { get; set; }
        public double ProgressBarWidth { get; set; } // يتم حساب العرض بناءً على النسبة المئوية
    }
}
