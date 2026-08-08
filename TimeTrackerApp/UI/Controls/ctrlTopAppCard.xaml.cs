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
    /// Interaction logic for ctrlTopAppCard.xaml
    /// </summary>
    public partial class ctrlTopAppCard : UserControl
    {
        public ctrlTopAppCard()
        {
            InitializeComponent();
            this.LinkTheme();
        }

        // 1. خاصية العنوان
        public static readonly DependencyProperty CardTitleProperty =
            DependencyProperty.Register("CardTitle", typeof(string), typeof(ctrlTopAppCard),
                new PropertyMetadata("Top App"));

        public string CardTitle
        {
            get { return (string)GetValue(CardTitleProperty); }
            set { SetValue(CardTitleProperty, value); }
        }

        // 2. خاصية قيمة الوقت
        public static readonly DependencyProperty TimeValueProperty =
            DependencyProperty.Register("TimeValue", typeof(string), typeof(ctrlTopAppCard),
                new PropertyMetadata("3h 12m"));

        public string TimeValue
        {
            get { return (string)GetValue(TimeValueProperty); }
            set { SetValue(TimeValueProperty, value); }
        }

        // 3. خاصية صورة الأيقونة
        public static readonly DependencyProperty AppIconSourceProperty =
            DependencyProperty.Register("AppIconSource", typeof(ImageSource), typeof(ctrlTopAppCard),
                new PropertyMetadata(null));

        public ImageSource AppIconSource
        {
            get { return (ImageSource)GetValue(AppIconSourceProperty); }
            set { SetValue(AppIconSourceProperty, value); }
        }
    }
}
