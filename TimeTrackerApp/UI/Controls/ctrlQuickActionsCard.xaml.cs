using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace TimeTrackerApp
{

    public class QuickActionItem
    {
        public string LabelText { get; set; }  // النص أسفل الأيقونة
        public string IconPath { get; set; }   // مسار الـ Path للأيقونة (من مادة ديزاين مثلاً)
        public ICommand ActionCommand { get; set; } // الأمر عند الضغط على الزر
    }


    /// <summary>
    /// Interaction logic for ctrlctrlQuickActionsCard.xaml
    /// </summary>
    public partial class ctrlQuickActionsCard : UserControl
    {
        public ctrlQuickActionsCard()
        {
            InitializeComponent();
            this.LinkTheme();
        }


        // 1. خاصية عنوان الكارت (CardTitle)
        public static readonly DependencyProperty CardTitleProperty =
            DependencyProperty.Register("CardTitle", typeof(string), typeof(ctrlQuickActionsCard),
                new PropertyMetadata("Quick Actions"));

        public string CardTitle
        {
            get { return (string)GetValue(CardTitleProperty); }
            set { SetValue(CardTitleProperty, value); }
        }

        // 2. خاصية مصدر بيانات الأزرار (ActionsSource)
        public static readonly DependencyProperty ActionsSourceProperty =
            DependencyProperty.Register("ActionsSource", typeof(ObservableCollection<QuickActionItem>), typeof(ctrlQuickActionsCard),
                new PropertyMetadata(new ObservableCollection<QuickActionItem>()));

        public ObservableCollection<QuickActionItem> ActionsSource
        {
            get { return (ObservableCollection<QuickActionItem>)GetValue(ActionsSourceProperty); }
            set { SetValue(ActionsSourceProperty, value); }
        }
    }
}