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
    /// Interaction logic for ctrlProductivityTrendCard.xaml
    /// </summary>
    public partial class ctrlProductivityTrendCard : UserControl
    {
        public ctrlProductivityTrendCard()
        {
            InitializeComponent();
            this.LinkTheme();
        }

        // 1. خاصية العنوان
        public static readonly DependencyProperty CardTitleProperty =
            DependencyProperty.Register("CardTitle", typeof(string), typeof(ctrlProductivityTrendCard),
                new PropertyMetadata("Productivity Trend"));

        public string CardTitle
        {
            get { return (string)GetValue(CardTitleProperty); }
            set { SetValue(CardTitleProperty, value); }
        }

        // 2. خاصية نسبة الإنتاجية (مثلاً "85%")
        public static readonly DependencyProperty PercentageValueProperty =
            DependencyProperty.Register("PercentageValue", typeof(string), typeof(ctrlProductivityTrendCard),
                new PropertyMetadata("85%"));

        public string PercentageValue
        {
            get { return (string)GetValue(PercentageValueProperty); }
            set { SetValue(PercentageValueProperty, value); }
        }

        private List<double> _percentages = new List<double> { 0, 0, 0, 0, 0, 0, 0 };
        private List<string> _days = new List<string> { "", "", "", "", "", "", "" };

        public void DrawGraph(List<double> percentages, List<string> days)
        {
            if (percentages == null || percentages.Count == 0) return;
            _percentages = percentages;
            _days = days;
            
            UpdateGraphLayout();
        }

        private void GraphCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateGraphLayout();
        }

        private void UpdateGraphLayout()
        {
            double width = GraphCanvas.ActualWidth;
            double height = GraphCanvas.ActualHeight;

            if (width == 0 || height == 0 || _percentages.Count == 0) return;

            PointCollection strokePoints = new PointCollection();
            PointCollection fillPoints = new PointCollection();

            double stepX = width / Math.Max(1, _percentages.Count - 1);
            
            // إضافة نقاط الأساس للـ Polygon
            fillPoints.Add(new Point(0, height));

            for (int i = 0; i < _percentages.Count; i++)
            {
                double val = _percentages[i];
                // تأمين القيمة بين 0 و 100
                if (val < 0) val = 0;
                if (val > 100) val = 100;

                double x = i * stepX;
                double y = height - ((val / 100.0) * height); // 100% تكون عند Y=0 (أعلى)
                
                // ترك مسافة بسيطة من الأعلى حتى لا يختفي الخط
                y = Math.Max(5, y);
                
                Point p = new Point(x, y);
                strokePoints.Add(p);
                fillPoints.Add(p);
            }

            // إغلاق الشكل للـ Polygon
            fillPoints.Add(new Point(width, height));

            GraphStrokeLine.Points = strokePoints;
            GraphFillPolygon.Points = fillPoints;

            // تحديث المؤشر ليكون عند آخر نقطة (أو النقطة الأعلى)
            if (strokePoints.Count > 0)
            {
                var lastPoint = strokePoints.Last();
                IndicatorPoint.Visibility = Visibility.Visible;
                TooltipBorder.Visibility = Visibility.Visible;
                Canvas.SetLeft(IndicatorPoint, lastPoint.X - (IndicatorPoint.Width / 2));
                Canvas.SetTop(IndicatorPoint, lastPoint.Y - (IndicatorPoint.Height / 2));
                
                // موضع الـ Tooltip
                Canvas.SetLeft(TooltipBorder, lastPoint.X - 15);
                Canvas.SetTop(TooltipBorder, lastPoint.Y - 25);
                
                // تحديث النسبة المئوية
                PercentageValue = $"{Math.Round(_percentages.Last())}%";
            }

            // تحديث الأيام في الأسفل
            DaysGrid.Children.Clear();
            foreach(var day in _days)
            {
                var brush = (Brush)this.TryFindResource("SecondaryText") ?? new SolidColorBrush(Color.FromRgb(102, 102, 102));
                DaysGrid.Children.Add(new TextBlock 
                { 
                    Text = day, 
                    HorizontalAlignment = HorizontalAlignment.Center, 
                    Foreground = brush, 
                    FontSize = 11 
                });
            }
        }
    }
}
