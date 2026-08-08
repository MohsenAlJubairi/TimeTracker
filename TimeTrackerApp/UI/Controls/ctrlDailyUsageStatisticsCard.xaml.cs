using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace TimeTrackerApp
{
    public partial class ctrlDailyUsageStatisticsCard : UserControl
    {
        public static readonly DependencyProperty ChartDataProperty =
            DependencyProperty.Register("ChartData", typeof(ObservableCollection<UsageBarItem>), typeof(ctrlDailyUsageStatisticsCard),
                new PropertyMetadata(null));

        public ObservableCollection<UsageBarItem> ChartData
        {
            get { return (ObservableCollection<UsageBarItem>)GetValue(ChartDataProperty); }
            set { SetValue(ChartDataProperty, value); }
        }

        public ctrlDailyUsageStatisticsCard()
        {
            InitializeComponent();
            this.LinkTheme();
            ChartData = new ObservableCollection<UsageBarItem>();
        }
    }

    public class UsageBarItem
    {
        public string Label { get; set; }
        public double HeightValue { get; set; } // القيمة من 0 إلى 70 (الحد الأقصى للارتفاع في التصميم)
    }
}
