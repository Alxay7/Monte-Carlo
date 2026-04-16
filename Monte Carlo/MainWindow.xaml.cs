using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Monte_Carlo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            double size = Math.Min(PlotCanvas.ActualWidth, PlotCanvas.ActualHeight);
            if (size == 0) size = Math.Min(PlotCanvas.Width, PlotCanvas.Height);

            double radius = size / 2.0;
            double centerX = radius;
            double centerY = radius;

            // Draw circle outline
            Ellipse circle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            Canvas.SetLeft(circle, centerX - radius);
            Canvas.SetTop(circle, centerY - radius);
            PlotCanvas.Children.Add(circle);

        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(CountTextBox.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Wprowadź poprawną dodatnią liczbę całkowitą dla liczby punktów.");
                return;
            }

            StartButton.IsEnabled = false;
            PlotCanvas.Children.Clear();

            double size = Math.Min(PlotCanvas.ActualWidth, PlotCanvas.ActualHeight);
            if (size == 0) size = Math.Min(PlotCanvas.Width, PlotCanvas.Height);

            double radius = size / 2.0;
            double centerX = radius;
            double centerY = radius;

            // Draw circle outline
            Ellipse circle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            Canvas.SetLeft(circle, centerX - radius);
            Canvas.SetTop(circle, centerY - radius);
            PlotCanvas.Children.Add(circle);

            var rand = new Random();
            int inside = 0;

            for (int i = 0; i < count; i++)
            {
                // random point in square [0, size]
                double x = rand.NextDouble() * size;
                double y = rand.NextDouble() * size;

                double dx = x - centerX;
                double dy = y - centerY;
                bool isInside = (dx * dx + dy * dy) <= (radius * radius);
                if (isInside) inside++;

                // draw point
                Ellipse pt = new Ellipse
                {
                    Width = 3,
                    Height = 3,
                    Fill = isInside ? Brushes.Green : Brushes.Red,
                    Stroke = null
                };
                Canvas.SetLeft(pt, x - 1.5);
                Canvas.SetTop(pt, y - 1.5);
                PlotCanvas.Children.Add(pt);

                if (i % Math.Max(1, count / 100) == 0 || i == count - 1)
                {
                    double piEstimate = 4.0 * inside / (i + 1);
                    ResultTextBlock.Text = $"PI: {piEstimate:F6}";
                    StatsTextBlock.Text = $"Punkty: {i + 1}, W środku: {inside}";
                    await System.Threading.Tasks.Task.Delay(1);
                }
            }

            StartButton.IsEnabled = true;
        }
    }
}