using System.Globalization;
using System.Windows;
using IdojarasFigyelo.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace IdojarasFigyelo
{
    public partial class TemperatureSpreadPieWindow : Window
    {
        private readonly MeasurementService _service;
        private readonly SKColor[] colorPalette = new SKColor[]
        {
        SKColors.CadetBlue,
        SKColors.MediumSeaGreen,
        SKColors.Orange,
        SKColors.MediumPurple,
        SKColors.Coral,
        SKColors.Goldenrod,
        SKColors.SteelBlue
        };

        public TemperatureSpreadPieWindow()
        {
            InitializeComponent();
            _service = new MeasurementService();
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Kérlek válassz kezdő és záró dátumot.", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var from = StartDatePicker.SelectedDate.Value.Date;
            var to = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            var data = _service.GetWeeklyTemperatureDeviation(from, to);

            if (!data.Any())
            {
                MessageBox.Show("Nincs elérhető adat a megadott időszakban.", "Nincs adat", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var total = data.Sum(x => x.Spread);
            int colorIndex = 0;

            TemperaturePieChart.Series = data
                .Select(entry => new PieSeries<double>
                {
                    Values = new[] { entry.Spread },
                    Name = entry.WeekLabel,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = point =>
                    {
                        var percent = (point.Model / total) * 100;
                        return percent.ToString("F1", CultureInfo.InvariantCulture) + "%";
                    },
                    Fill = new SolidColorPaint(colorPalette[colorIndex++ % colorPalette.Length])
                })
                .Cast<ISeries>()
                .ToArray();
        }
    }
}
