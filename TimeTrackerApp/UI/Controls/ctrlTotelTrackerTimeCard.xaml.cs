using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TimeTrackerApp
{
    /// <summary>
    /// Interaction logic for ctrlTotelTrackerTimeCard.xaml
    /// </summary>
    public partial class ctrlTotelTrackerTimeCard : UserControl
    {
        public ctrlTotelTrackerTimeCard()
        {
            InitializeComponent();
            this.LinkTheme();
        }
        public static readonly DependencyProperty TitleTextProperty =
           DependencyProperty.Register("TitleText", typeof(string), typeof(ctrlTotelTrackerTimeCard),
               new PropertyMetadata("Total Tracked Time"));

        public string TitleText
        {
            get { return (string)GetValue(TitleTextProperty); }
            set { SetValue(TitleTextProperty, value); }
        }

        // 2. خاصية قيمة الوقت (TimeValue)
        public static readonly DependencyProperty TimeValueProperty =
            DependencyProperty.Register("TimeValue", typeof(string), typeof(ctrlTotelTrackerTimeCard),
                new PropertyMetadata("08h 45m"));

        public string TimeValue
        {
            get { return (string)GetValue(TimeValueProperty); }
            set { SetValue(TimeValueProperty, value); }
        }

        // 3. خاصية لون الخلفية (CardBackground)
        public static readonly DependencyProperty CardBackgroundProperty =
            DependencyProperty.Register("CardBackground", typeof(Brush), typeof(ctrlTotelTrackerTimeCard),
                new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4D977A"))));

        public Brush CardBackground
        {
            get { return (Brush)GetValue(CardBackgroundProperty); }
            set { SetValue(CardBackgroundProperty, value); }
        }
    }
}
