using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TimeTrackerApp
{
    public partial class ctrlRecentSessionsCard : UserControl
    {
        public static readonly DependencyProperty SessionsProperty =
            DependencyProperty.Register("Sessions", typeof(ObservableCollection<RecentSessionItem>), typeof(ctrlRecentSessionsCard),
                new PropertyMetadata(null));

        public ObservableCollection<RecentSessionItem> Sessions
        {
            get { return (ObservableCollection<RecentSessionItem>)GetValue(SessionsProperty); }
            set { SetValue(SessionsProperty, value); }
        }

        public ctrlRecentSessionsCard()
        {
            InitializeComponent();
            this.LinkTheme();
            Sessions = new ObservableCollection<RecentSessionItem>();
        }
    }

    public class RecentSessionItem
    {
        public ImageSource AppIconSource { get; set; }
        public string AppName { get; set; }
        public string SessionTitle { get; set; }
        public string DurationText { get; set; }
        public string SecondsText { get; set; }
        public string TimeText { get; set; }
    }
}
